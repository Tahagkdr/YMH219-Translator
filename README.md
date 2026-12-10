# YMH219-Translator# YMH219-Translator

MyMemory çeviri API'sine bağlanarak metni seçilen dile çeviren çok dilli bir Windows Forms uygulamasıdır.

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET (Windows Forms)
- HttpClient ile web API çağrısı, async/await
- System.Text.Json ile JSON çözümleme
- API: **MyMemory** (ücretsiz, anahtarsız). API anahtarı kullanılmadığı için depoda gizli bilgi yoktur.
- Ek NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. `git clone https://github.com/Tahagkdr/YMH219-Translator.git`
2. `Translator` klasöründeki çözüm dosyasını Visual Studio ile açın.
3. `F5` tuşuna basın. Uygulama internet bağlantısı gerektirir.
4. Kaynak ve hedef dili seçin, metni yazıp **Çevir** düğmesine basın.

## Temel Özellikler

- 9 dil arasında seçim (Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Japonca)
- Dilleri tek tuşla değiştirme (⇄)
- Asenkron istek, çeviri sürerken arayüz donmaz
- Çeviri geçmişini listeleme ve `.txt` dosyasına kaydetme
- Çeviri işlemi ayrı `CeviriServisi` sınıfında yapılır
- İnternet yokluğu, zaman aşımı ve servis hatalarında anlaşılır mesaj, uygulama kapanmaz

## Ekran Görüntüleri

![Çeviri](ekran1.png)

![Çevrimdışı hata](ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Ücretsiz API günlük kullanım sınırına sahiptir ve metin 250 karakterle sınırlandırılmıştır.
- Çeviri kalitesi servise bağlıdır, uzun ve karmaşık cümlelerde hata olabilir.
- Çeviri geçmişi yalnızca uygulama açıkken tutulur, istenirse dosyaya kaydedilir.
- Sesli okuma özelliği yoktur.

## Öğrenci

- **Ad Soyad:** Muhammed Taha Gökdere
- **Öğrenci Numarası:** 250541092