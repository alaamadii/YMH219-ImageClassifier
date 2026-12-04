# YMH219 Image Classifier

YMH 219 Nesne Tabanlı Programlama dersi için C#, Windows Forms ve ML.NET ile geliştirilen eğitim amaçlı görüntü sınıflandırma projesidir. Proje kararı olarak uygulama; `Plastic`, `Paper`, `Glass` ve `Metal` sınıflarını hedefleyen bir **Smart Waste Image Classifier** olacaktır.

> Durum: Phase 2 tamamlandı: TrashNet hazırlama pipeline'ı, gerçek ML.NET training/evaluation ve doğrulanmış `models/classifier.zip` hazırdır. Windows Forms prediction integration ve son kullanıcı arayüzü henüz uygulanmamıştır.

## Teknolojiler ve NuGet paketleri

- C# / .NET 10 (`net10.0`, Windows Forms için `net10.0-windows`)
- Windows Forms
- ML.NET 6.0.0
  - Phase 1 referansı: `Microsoft.ML` 6.0.0
  - Training: `Microsoft.ML.Vision` 6.0.0
  - CPU runtime: `SciSharp.TensorFlow.Redist` 2.10.0 ve `TensorFlow.NET` 0.100.2
- xUnit
- Visual Studio 2022 veya üzeri; geliştirme ortamında Visual Studio Community 2026 kullanılmıştır

Kullanılan paket sürümleri proje dosyalarında sabitlenmiştir. `Microsoft.ML.ImageAnalytics` 6.0.0 uyumlu olmakla birlikte uygulanan byte-array pipeline için gerekli olmadığından eklenmemiştir. ML.NET 6 paketleri `.NET Standard 2.0` hedeflediğinden `.NET 10` tarafından kullanılabilir.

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

Training araçları için temel komutlar:

```powershell
dotnet run --project src/ImageClassifier.Training -- runtime-smoke
dotnet run --project src/ImageClassifier.Training -- prepare --dataset dataset/raw/trashnet/dataset-resized
dotnet run --project src/ImageClassifier.Training -- train --dataset dataset/raw/trashnet/dataset-resized
dotnet run --project src/ImageClassifier.Training -- evaluate --model models/classifier.zip --dataset dataset/raw/trashnet/dataset-resized
```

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

MIT lisanslı TrashNet seçilmiştir. Dört hedef sınıftan dengeli 400 görüntü kullanılır: sınıf başına 70 train, 15 validation ve 15 test. Raw görüntüler Git'e eklenmez; yeniden üretilebilir manifest repository'de tutulur. Ayrıntılar için [docs/DATASET.md](docs/DATASET.md) dosyasına bakın.

## Eğitim ortamı

- İşletim sistemi: Windows 10.0.22631, x64
- .NET SDK: 10.0.402
- ML.NET: 6.0.0
- GPU: NVIDIA GeForce RTX 3050 Laptop GPU, 4 GB VRAM
- CUDA Toolkit: Kurulu değil (`nvcc` bulunamadı)
- İlk yaklaşım: CPU tabanlı eğitim

Gerçek eğitim süresi, kullanılan işlemci, bellek, model mimarisi ve metrikler ancak model eğitildikten sonra kaydedilecektir. Sonuçlar uydurulmayacaktır.

## Bilinen sınırlamalar ve geliştirme notları

- TrashNet kontrollü arka plan görüntülerinden oluştuğu için gerçek yaşam görüntülerinde domain shift beklenir.
- Son Windows Forms arayüzü henüz tasarlanmadı.
- GPU eğitimi seçilmedi. Algılanan GPU 4 GB VRAM'e sahip ve CUDA Toolkit kurulu değil.
- Windows Forms model entegrasyonu Phase 3'e bırakılmıştır.
- Gerçek test sonucu: Micro Accuracy 0,85; Macro Accuracy 0,85; Log Loss 0,4327. Ayrıntılar `docs/MODEL_EVALUATION.md` içindedir.

## Öğrenci bilgileri

- Ad Soyad: `<ÖĞRENCİ_ADI_SOYADI>`
- Öğrenci Numarası: `<ÖĞRENCİ_NUMARASI>`

## Dokümantasyon

- [Gereksinimler](docs/REQUIREMENTS.md)
- [Mimari](docs/ARCHITECTURE.md)
- [Veri seti](docs/DATASET.md)
- [Model eğitimi](docs/MODEL_TRAINING.md)
- [Model değerlendirmesi](docs/MODEL_EVALUATION.md)
- [Geliştirme planı](docs/DEVELOPMENT_PLAN.md)
- [Teslim kontrol listesi](docs/SUBMISSION_CHECKLIST.md)
