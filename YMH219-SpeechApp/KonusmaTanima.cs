using System.Text.Json;
using NAudio.Wave;
using Vosk;

namespace YMH219_SpeechApp
{
    // Sesten metne dönüşüm. NAudio mikrofonu okur, Vosk sesi çevrimdışı tanır.
    public class KonusmaTanima : IDisposable
    {
        private const int OrneklemeHizi = 16000;

        private readonly object _kilit = new();
        private Model? _model;
        private VoskRecognizer? _tanici;
        private WaveInEvent? _mikrofon;
        private bool _kapatildi;

        public event Action<string>? KismiSonuc;     // Konuşma sürerken tahmin
        public event Action<string>? Sonuc;          // Tamamlanan cümle
        public event Action<Exception?>? Durdu;      // Dinleme bitti

        public bool ModelHazir => _model != null;
        public bool Dinliyor => _mikrofon != null;

        // Geçerli bir model klasöründe final.mdl dosyası bulunur.
        public static bool ModelKlasoruMu(string yol) =>
            Directory.Exists(yol) &&
            Directory.EnumerateFiles(yol, "final.mdl", SearchOption.AllDirectories).Any();

        public async Task ModelYukleAsync(string yol)
        {
            if (!ModelKlasoruMu(yol))
                throw new DirectoryNotFoundException("Seçilen klasörde Vosk modeli yok: " + yol);

            // Yükleme uzun sürebildiği için arka planda yapılır.
            Model model = await Task.Run(() => new Model(yol));

            if (_kapatildi)
            {
                model.Dispose();
                return;
            }

            _model?.Dispose();
            _model = model;
        }

        public void Baslat()
        {
            if (_model == null)
                throw new InvalidOperationException("Önce konuşma modeli yüklenmelidir.");
            if (Dinliyor) return;

            try
            {
                _tanici = new VoskRecognizer(_model, OrneklemeHizi);
                _mikrofon = new WaveInEvent
                {
                    WaveFormat = new WaveFormat(OrneklemeHizi, 16, 1)   // 16 kHz, 16 bit, mono
                };
                _mikrofon.DataAvailable += SesGeldi;
                _mikrofon.RecordingStopped += KayitDurdu;
                _mikrofon.StartRecording();
            }
            catch
            {
                KaynaklariBirak();
                throw;
            }
        }

        public void Durdur() => _mikrofon?.StopRecording();

        // Arka plan iş parçacığında, her ses parçası için çağrılır.
        private void SesGeldi(object? sender, WaveInEventArgs e)
        {
            bool cumleBitti;
            string json;

            lock (_kilit)
            {
                if (_tanici == null) return;

                cumleBitti = _tanici.AcceptWaveform(e.Buffer, e.BytesRecorded);
                json = cumleBitti ? _tanici.Result() : _tanici.PartialResult();
            }

            if (cumleBitti)
                SonucBildir(json);
            else
                KismiSonuc?.Invoke(MetniAl(json, "partial"));
        }

        private void KayitDurdu(object? sender, StoppedEventArgs e)
        {
            string son = "";
            lock (_kilit)
            {
                if (_tanici != null && e.Exception == null)
                    son = _tanici.FinalResult();   // Yarım kalan cümle
            }

            KaynaklariBirak();

            if (son.Length > 0)
                SonucBildir(son);

            Durdu?.Invoke(e.Exception);
        }

        private void SonucBildir(string json)
        {
            string metin = MetniAl(json, "text");
            if (metin.Length > 0)
                Sonuc?.Invoke(metin);
        }

        // Vosk sonuçları JSON biçiminde verir.
        private static string MetniAl(string json, string alan)
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            return belge.RootElement.TryGetProperty(alan, out JsonElement deger)
                ? deger.GetString() ?? ""
                : "";
        }

        private void KaynaklariBirak()
        {
            WaveInEvent? mikrofon = _mikrofon;
            _mikrofon = null;
            mikrofon?.Dispose();

            lock (_kilit)
            {
                _tanici?.Dispose();
                _tanici = null;
            }
        }

        public void Dispose()
        {
            _kapatildi = true;

            if (_mikrofon != null)
            {
                _mikrofon.DataAvailable -= SesGeldi;
                _mikrofon.RecordingStopped -= KayitDurdu;
            }

            KaynaklariBirak();
            _model?.Dispose();
            _model = null;
        }
    }
}
