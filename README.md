# YMH219-Translator

Çok Dilli Sözlük ve Çeviri Uygulaması — Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevi.

Kullanıcının seçtiği kaynak dilden hedef dile metin çeviren bir Windows Forms uygulamasıdır. Çeviri, **MyMemory** ücretsiz (API anahtarı gerektirmeyen) web servisi ile yapılır.

## Kullanılan Teknolojiler
- C# / .NET 8, Windows Forms
- `HttpClient` ile web API çağrısı
- `async/await` (arayüz çeviri sırasında donmaz)
- `System.Text.Json` ile JSON çözümleme
- Ek NuGet paketi kullanılmamıştır
- API tercihi: **MyMemory** (anahtarsız, https://api.mymemory.translated.net)

## Kurulum ve Çalıştırma
1. Windows'ta Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü) ve .NET 8 SDK kurulu olmalı.
2. Depoyu klonlayın: `git clone https://github.com/sevvalduran0/YMH219-Translator.git`
3. `YMH219-Translator.csproj` dosyasını Visual Studio ile açın.
4. `F5` ile çalıştırın (internet bağlantısı gerekir).

## Temel Özellikler
- Kaynak/hedef dil seçimi (hazır dil listesi) ve dilleri tek tuşla değiştirme
- Asenkron çeviri; istek sürerken buton devre dışı ve "Çevriliyor..." bilgisi gösterilir
- Çeviri mantığı ayrı `CeviriServisi` sınıfında
- Ağ/servis/zaman aşımı hatalarında anlaşılır mesaj; uygulama kapanmaz
- Çeviri geçmişi listesi ve geçmişi `.txt` dosyasına kaydetme

## Ekran Görüntüleri
<img width="691" height="581" alt="ekodev8-2" src="https://github.com/user-attachments/assets/57e52d1b-9313-4ffb-b28d-5a730a803d9c" />
<img width="692" height="582" alt="ekodev8" src="https://github.com/user-attachments/assets/ae721bd5-c809-4a9a-a787-ece42865adf3" />


## Bilinen Sınırlamalar
- MyMemory ücretsiz sürümünde tek istekte en fazla 500 karakter ve günlük kullanım sınırı vardır.
- İnternet bağlantısı olmadan çeviri yapılamaz.
- Çeviri kalitesi servise bağlıdır; uzun/deyimsel metinlerde hata olabilir.

## Öğrenci
Şevval Duran — 240541088
