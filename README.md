# YMH219 Image Classifier

YMH 219 Nesne Tabanlı Programlama dersi için C#, Windows Forms ve ML.NET ile geliştirilen eğitim amaçlı görüntü sınıflandırma projesidir. Proje kararı olarak uygulama; `Plastic`, `Paper`, `Glass` ve `Metal` sınıflarını hedefleyen bir **Smart Waste Image Classifier** olacaktır.

> Durum: Phase 1 temel proje yapısı hazırlanmıştır. Veri seti seçimi, model eğitimi, tahmin servisi ve son kullanıcı arayüzü henüz uygulanmamıştır.

## Teknolojiler ve NuGet paketleri

- C# / .NET 10 (`net10.0`, Windows Forms için `net10.0-windows`)
- Windows Forms
- ML.NET 6.0.0
  - Phase 1 referansı: `Microsoft.ML` 6.0.0
  - Phase 2 için doğrulanan adaylar: `Microsoft.ML.Vision` 6.0.0 ve `Microsoft.ML.ImageAnalytics` 6.0.0
- xUnit
- Visual Studio 2022 veya üzeri; geliştirme ortamında Visual Studio Community 2026 kullanılmıştır

Kullanılan paket sürümü proje dosyasında sabitlenmiştir. Vision ve ImageAnalytics referansları, Phase 2'de gerçek training pipeline ve TensorFlow runtime seçimi doğrulandıktan sonra eklenecektir. ML.NET 6 paketleri `.NET Standard 2.0` hedeflediğinden `.NET 10` tarafından kullanılabilir. Bu makinede yalnızca .NET SDK `10.0.402` kurulu olduğu ve Windows Forms şablonu doğrulandığı için Phase 1 hedefi olarak .NET 10 seçilmiştir.

## Kurulum

1. Windows üzerinde .NET SDK 10.0.402 veya `global.json` ile uyumlu daha yeni bir 10.0 patch sürümü kurun.
2. Repository'yi klonlayın:

   ```powershell
   git clone https://github.com/alaamadii/YMH219-ImageClassifier.git
   cd YMH219-ImageClassifier
   ```

3. Paketleri geri yükleyin:

   ```powershell
   dotnet restore
   ```

## Derleme ve çalıştırma

```powershell
dotnet build --configuration Release
dotnet run --project src/ImageClassifier.App/ImageClassifier.App.csproj
dotnet test --configuration Release
```

Phase 1 uygulaması yalnızca derlenebilir Windows Forms iskeletidir; henüz gerçek sınıflandırma yapmaz.

## Temel özellikler

Planlanan zorunlu özellikler:

- Kullanıcının cihazından görüntü seçmesi
- Seçilen görüntünün `PictureBox` içinde gösterilmesi
- Eğitilmiş ML.NET modeliyle tahmin
- Tahmin edilen etiketin ve mümkünse güven skorunun gösterilmesi
- Geçersiz görüntü ve eksik/geçersiz model hatalarının yönetilmesi

Planlanan proje geliştirmeleri:

- Dört atık sınıfı
- Tüm sınıfların skorları
- Batch Classification
- CSV sonuç dışa aktarma

Bu özellikler Phase 1 kapsamında tamamlanmış kabul edilmez.

## Ekran görüntüleri

Ödev tesliminde çalışan uygulamaya ait en az iki gerçek ekran görüntüsü burada yer alacaktır. Phase 1'de nihai arayüz bulunmadığı için sahte veya temsili ekran görüntüsü eklenmemiştir.

## Veri seti bilgisi

Nihai veri seti henüz seçilmemiştir. Kaynak, lisans, sınıf dağılımı ve train/validation/test ayrımı seçimden sonra gerçek değerlerle belgelenecektir. Seçim ölçütleri için [dataset/README.md](dataset/README.md) dosyasına bakın.

## Eğitim ortamı

- İşletim sistemi: Windows 10.0.22631, x64
- .NET SDK: 10.0.402
- ML.NET: 6.0.0
- GPU: NVIDIA GeForce RTX 3050 Laptop GPU, 4 GB VRAM
- CUDA Toolkit: Kurulu değil (`nvcc` bulunamadı)
- İlk yaklaşım: CPU tabanlı eğitim

Gerçek eğitim süresi, kullanılan işlemci, bellek, model mimarisi ve metrikler ancak model eğitildikten sonra kaydedilecektir. Sonuçlar uydurulmayacaktır.

## Bilinen sınırlamalar ve geliştirme notları

- Veri seti ve lisansı henüz kesinleşmedi.
- Model henüz eğitilmedi; doğruluk veya performans sonucu yok.
- Son Windows Forms arayüzü henüz tasarlanmadı.
- GPU eğitimi seçilmedi. Algılanan GPU 4 GB VRAM'e sahip ve CUDA Toolkit kurulu değil.
- ML.NET Image Classification trainer için gereken TensorFlow native runtime paketi, eğitim yaklaşımı kesinleştirildikten sonra ayrıca doğrulanacaktır.

## Öğrenci bilgileri

- Ad Soyad: `<ÖĞRENCİ_ADI_SOYADI>`
- Öğrenci Numarası: `<ÖĞRENCİ_NUMARASI>`

## Dokümantasyon

- [Gereksinimler](docs/REQUIREMENTS.md)
- [Mimari](docs/ARCHITECTURE.md)
- [Geliştirme planı](docs/DEVELOPMENT_PLAN.md)
- [Teslim kontrol listesi](docs/SUBMISSION_CHECKLIST.md)
