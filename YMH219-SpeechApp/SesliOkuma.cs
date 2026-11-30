using NAudio.Wave;
using Windows.Media.SpeechSynthesis;

namespace YMH219_SpeechApp
{
    public enum OkumaDurumu
    {
        Durdu,
        Hazirlaniyor,
        Okuyor,
        Duraklatildi
    }

    // Metinden sese dönüşüm. Ses Windows ile üretilir, NAudio ile çalınır.
    public class SesliOkuma : IDisposable
    {
        private readonly SpeechSynthesizer _sentez = new();
        private WaveOutEvent? _cikis;
        private WaveFileReader? _okuyucu;
        private int _istekNo;   // Hazırlanırken durdurulan isteği ayırt eder

        public event Action? DurumDegisti;

        public OkumaDurumu Durum { get; private set; } = OkumaDurumu.Durdu;

        public static List<VoiceInformation> Sesler => SpeechSynthesizer.AllVoices.ToList();

        public async Task BaslatAsync(string metin, VoiceInformation ses, double hiz)
        {
            Durdur();
            int istek = _istekNo;
            DurumAyarla(OkumaDurumu.Hazirlaniyor);

            try
            {
                _sentez.Voice = ses;
                _sentez.Options.SpeakingRate = hiz;

                // Metin, bellekte bir WAV ses akışına dönüştürülür.
                using SpeechSynthesisStream akis = await _sentez.SynthesizeTextToStreamAsync(metin);
                using Stream kaynak = akis.AsStreamForRead();
                MemoryStream bellek = new();
                await kaynak.CopyToAsync(bellek);
                bellek.Position = 0;

                if (istek != _istekNo) return;   // Beklerken durduruldu.

                _okuyucu = new WaveFileReader(bellek);
                _cikis = new WaveOutEvent();
                _cikis.Init(_okuyucu);
                _cikis.PlaybackStopped += CalmaBitti;
                _cikis.Play();
                DurumAyarla(OkumaDurumu.Okuyor);
            }
            catch
            {
                Durdur();
                throw;
            }
        }

        public void DuraklatVeyaDevam()
        {
            if (_cikis == null) return;

            if (Durum == OkumaDurumu.Okuyor)
            {
                _cikis.Pause();
                DurumAyarla(OkumaDurumu.Duraklatildi);
            }
            else if (Durum == OkumaDurumu.Duraklatildi)
            {
                _cikis.Play();
                DurumAyarla(OkumaDurumu.Okuyor);
            }
        }

        public void Durdur()
        {
            _istekNo++;
            KaynaklariBirak();
            DurumAyarla(OkumaDurumu.Durdu);
        }

        private void CalmaBitti(object? sender, StoppedEventArgs e)
        {
            // Eski bir oynatıcıdan gelen olay yok sayılır.
            if (sender == _cikis)
                Durdur();
        }

        // Ses aygıtı ve akış serbest bırakılır.
        private void KaynaklariBirak()
        {
            WaveOutEvent? cikis = _cikis;
            _cikis = null;
            cikis?.Dispose();

            _okuyucu?.Dispose();
            _okuyucu = null;
        }

        private void DurumAyarla(OkumaDurumu durum)
        {
            Durum = durum;
            DurumDegisti?.Invoke();
        }

        public void Dispose()
        {
            _istekNo++;
            KaynaklariBirak();
            _sentez.Dispose();
        }
    }
}
