# YMH219 Konuşma ve Metin Uygulaması

Metni sesli okuyan ve mikrofondan alınan Türkçe konuşmayı metne çeviren Windows Forms uygulaması.

## Öğrenci
- Ad Soyad: **(Murat Baycan)**
- Öğrenci No: **(240541022)**

## Kullanılan Teknolojiler / NuGet Paketleri
- C#, .NET 10 (Windows Forms)
- Windows.Media.SpeechSynthesis (metinden sese)
- NAudio 2.2.1 (mikrofon ve ses çalma)
- Vosk 0.3.38 (çevrimdışı konuşma tanıma)

## Kurulum ve Çalıştırma
1. Depoyu klonlayın.
2. https://alphacephei.com/vosk/models adresinden `vosk-model-small-tr-0.3` modelini indirin
   (Apache 2.0, yaklaşık 35 MB). Model depoya dahil değildir.
3. Zip dosyasını `%AppData%\YMH219-SpeechApp\` klasörüne ayıklayın
   (veya uygulamada **Model Seç** ile klasörü gösterin).
4. `.slnx` dosyasını Visual Studio ile açın ve `F5` ile çalıştırın (NuGet paketleri internetten indirilir).

Gereksinimler: 64 bit Windows 10/11, mikrofon, okuma için kurulu bir Windows sesi (örneğin Microsoft Tolga).

## Temel Özellikler
- Metni seçilen sesle okuma: Başlat, Duraklat/Devam Et, Durdur, Temizle
- Ses ve hız seçimi
- Mikrofondan Türkçe konuşma tanıma (anlık ve kesin sonuç, zaman damgalı)
- Tanınan metni `.txt` dosyasına kaydetme
- Aktif işlemin gösterilmesi ve mikrofon/model hatalarının bildirilmesi

## Ekran Görüntüleri
![Metni okuma](screenshots/okuma.png)
![Konuşma tanıma](screenshots/tanima.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Küçük model kullanıldığı için tanıma hataları olabilir; noktalama eklenmez.
- Model yolunda Türkçe karakter bulunması yüklemeyi engelleyebilir.
- Okuma ve dinleme aynı anda yapılmaz.
