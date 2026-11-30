using System.Text;
using Windows.Media.SpeechSynthesis;

namespace YMH219_SpeechApp
{
    // Kullanıcı etkileşimini yönetir ve aktif işlemi gösterir.
    public partial class Form1 : Form
    {
        private readonly SesliOkuma _okuma = new();
        private readonly KonusmaTanima _tanima = new();
        private List<VoiceInformation> _sesler = new();
        private bool _modelYukleniyor;

        // %AppData%\YMH219-SpeechApp\vosk-model-small-tr-0.3
        private static readonly string VarsayilanModelYolu = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-SpeechApp", "vosk-model-small-tr-0.3");

        public Form1()
        {
            InitializeComponent();

            _okuma.DurumDegisti += ArayuzuGuncelle;

            // Tanıma olayları arka plandan gelebilir; arayüz iş parçacığına aktarılır.
            _tanima.KismiSonuc += metin => ArayuzdeCalistir(() => lblKismi.Text = metin);
            _tanima.Sonuc += metin => ArayuzdeCalistir(() => SonucEkle(metin));
            _tanima.Durdu += hata => ArayuzdeCalistir(() => DinlemeBitti(hata));
        }

        private async void Form1_Load(object? sender, EventArgs e)
        {
            SesleriDoldur();
            ArayuzuGuncelle();

            if (KonusmaTanima.ModelKlasoruMu(VarsayilanModelYolu))
                await ModelYukleAsync(VarsayilanModelYolu);
        }

        private void SesleriDoldur()
        {
            try
            {
                _sesler = SesliOkuma.Sesler;
            }
            catch (Exception ex)
            {
                HataGoster("Sesler okunamadı.", ex);
                return;
            }

            foreach (VoiceInformation ses in _sesler)
                cmbSes.Items.Add($"{ses.DisplayName} ({ses.Language})");

            if (_sesler.Count == 0) return;

            // Varsa Türkçe ses seçilir.
            int turkce = _sesler.FindIndex(s => s.Language.StartsWith("tr"));
            cmbSes.SelectedIndex = Math.Max(turkce, 0);
        }

        // ---------- Metinden sese ----------

        private async void btnOku_Click(object? sender, EventArgs e)
        {
            string metin = txtOkunacak.Text.Trim();

            if (metin.Length == 0 || cmbSes.SelectedIndex < 0)
            {
                MessageBox.Show("Okunacak metni yazın ve bir ses seçin.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                await _okuma.BaslatAsync(metin, _sesler[cmbSes.SelectedIndex], (double)numHiz.Value);
            }
            catch (Exception ex)
            {
                if (!IsDisposed) HataGoster("Metin seslendirilemedi.", ex);
            }
        }

        private void btnDuraklat_Click(object? sender, EventArgs e) => _okuma.DuraklatVeyaDevam();

        private void btnOkumaDurdur_Click(object? sender, EventArgs e) => _okuma.Durdur();

        private void btnOkumaTemizle_Click(object? sender, EventArgs e)
        {
            _okuma.Durdur();
            txtOkunacak.Clear();
        }

        // ---------- Sesten metne ----------

        private async void btnModelSec_Click(object? sender, EventArgs e)
        {
            using FolderBrowserDialog pencere = new()
            {
                Description = "Vosk model klasörünü seçin"
            };

            if (pencere.ShowDialog(this) == DialogResult.OK)
                await ModelYukleAsync(pencere.SelectedPath);
        }

        private async Task ModelYukleAsync(string yol)
        {
            _modelYukleniyor = true;
            ArayuzuGuncelle();

            try
            {
                await _tanima.ModelYukleAsync(yol);
            }
            catch (Exception ex)
            {
                if (!IsDisposed) HataGoster("Konuşma modeli yüklenemedi.", ex);
            }

            _modelYukleniyor = false;
            if (!IsDisposed) ArayuzuGuncelle();
        }

        private void btnDinle_Click(object? sender, EventArgs e)
        {
            try
            {
                _tanima.Baslat();
            }
            catch (Exception ex)
            {
                HataGoster("Mikrofona erişilemedi veya tanıma başlatılamadı. " +
                           "Mikrofonun bağlı olduğunu ve Windows gizlilik iznini kontrol edin.", ex);
            }

            ArayuzuGuncelle();
        }

        private void btnDinlemeDurdur_Click(object? sender, EventArgs e) => _tanima.Durdur();

        private void SonucEkle(string metin)
        {
            txtSonuc.AppendText($"[{DateTime.Now:HH:mm:ss}] {metin}{Environment.NewLine}");
            lblKismi.Text = "";
            ArayuzuGuncelle();
        }

        private void DinlemeBitti(Exception? hata)
        {
            lblKismi.Text = "";
            ArayuzuGuncelle();

            if (hata != null)
                HataGoster("Dinleme beklenmedik şekilde durdu.", hata);
        }

        private void btnTanimaTemizle_Click(object? sender, EventArgs e)
        {
            txtSonuc.Clear();
            lblKismi.Text = "";
            ArayuzuGuncelle();
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog pencere = new()
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                DefaultExt = "txt",
                FileName = "tanima-sonucu"
            };

            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                File.WriteAllText(pencere.FileName, txtSonuc.Text, Encoding.UTF8);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                HataGoster("Dosya kaydedilemedi.", ex);
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _okuma.DurumDegisti -= ArayuzuGuncelle;
            _okuma.Dispose();
            _tanima.Dispose();
        }

        // ---------- Yardımcı metotlar ----------

        // Aktif işleme göre durum yazısını ve düğmeleri ayarlar.
        // Okuma ve dinleme aynı anda yapılmaz; mikrofon hoparlörü duymasın.
        private void ArayuzuGuncelle()
        {
            bool dinliyor = _tanima.Dinliyor;
            bool okumaBos = _okuma.Durum == OkumaDurumu.Durdu;
            bool okuyorVeyaBekliyor = _okuma.Durum is OkumaDurumu.Okuyor or OkumaDurumu.Duraklatildi;

            btnOku.Enabled = okumaBos && !dinliyor;
            btnDuraklat.Enabled = okuyorVeyaBekliyor;
            btnDuraklat.Text = _okuma.Durum == OkumaDurumu.Duraklatildi ? "Devam Et" : "Duraklat";
            btnOkumaDurdur.Enabled = !okumaBos;

            btnModelSec.Enabled = !dinliyor && !_modelYukleniyor;
            btnDinle.Enabled = _tanima.ModelHazir && !dinliyor && okumaBos && !_modelYukleniyor;
            btnDinlemeDurdur.Enabled = dinliyor;
            btnKaydet.Enabled = txtSonuc.TextLength > 0;

            string durum;
            if (dinliyor) durum = "● Dinleniyor, konuşabilirsiniz";
            else if (_okuma.Durum == OkumaDurumu.Hazirlaniyor) durum = "Ses hazırlanıyor...";
            else if (_okuma.Durum == OkumaDurumu.Okuyor) durum = "● Metin okunuyor";
            else if (_okuma.Durum == OkumaDurumu.Duraklatildi) durum = "‖ Okuma duraklatıldı";
            else if (_modelYukleniyor) durum = "Konuşma modeli yükleniyor...";
            else if (!_tanima.ModelHazir) durum = "Hazır. Dinlemek için Model Seç ile modeli yükleyin.";
            else durum = "Hazır";

            lblDurum.Text = durum;
        }

        private void ArayuzdeCalistir(Action islem)
        {
            if (!IsDisposed && IsHandleCreated)
                BeginInvoke(islem);
        }

        private void HataGoster(string mesaj, Exception ex)
        {
            MessageBox.Show($"{mesaj}\n\nAyrıntı: {ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
