# YMH219 Image Classifier

YMH 219 Nesne Tabanlı Programlama dersi için C#, Windows Forms ve ML.NET ile geliştirilen bir **Smart Waste Image Classifier** uygulamasıdır. Uygulama bir atık görüntüsünü `Plastic`, `Paper`, `Glass` veya `Metal` olarak sınıflandırır.

> Durum: Phase 4 yerel QA tamamlandı. Gerçek ML.NET modeli Windows Forms uygulamasına entegredir; genişletilmiş otomatik testler, gerçek UI smoke testi ve izole Windows x64 publish doğrulaması uygulanmıştır.

## Teknolojiler

- C# / .NET 10 (`net10.0`, Windows Forms için `net10.0-windows`)
- Windows Forms
- ML.NET 6.0.0
- TensorFlow.NET 0.100.2 ve SciSharp.TensorFlow.Redist 2.10.0 CPU runtime
- SkiaSharp 3.119.2
- xUnit

Paket sürümleri proje dosyalarında sabitlenmiştir. `Microsoft.ML.ImageAnalytics` kullanılan byte-array pipeline için gerekli olmadığından eklenmemiştir.

## Kurulum ve çalıştırma

Windows üzerinde `global.json` ile uyumlu .NET 10 SDK kurulu olmalıdır.

```powershell
git clone https://github.com/alaamadii/YMH219-ImageClassifier.git
cd YMH219-ImageClassifier
dotnet restore YMH219-ImageClassifier.sln
dotnet build YMH219-ImageClassifier.sln --configuration Release
dotnet run --project src/ImageClassifier.App/ImageClassifier.App.csproj
```

Testleri çalıştırmak için:

```powershell
dotnet test YMH219-ImageClassifier.sln --configuration Release
```

Uygulama derlenirken `models/classifier.zip` ve `models/model-info.json`, uygulama çıktısındaki `Models/` dizinine kopyalanır. Modeli yeniden eğitmek uygulamayı çalıştırmak için gerekli değildir.

## Kullanım

1. **Görüntü Seç** ile bir `.jpg`, `.jpeg` veya `.png` dosyası seçin.
2. Görüntüyü önizleme alanında kontrol edin.
3. **Tahmin Et** düğmesine basın.
4. Tahmin edilen kategori, güven skoru, inference süresi ve bütün sınıf skorlarını inceleyin.
5. **Temizle** ile seçimi ve sonucu sıfırlayın.

Ayrıntılı kullanım ve hata mesajları için [Kullanıcı Rehberi](docs/USER_GUIDE.md) dosyasına bakın.

## Uygulanan özellikler

- Kullanıcının cihazından görüntü seçmesi
- Seçilen görüntünün `PictureBox` içinde, en-boy oranı korunarak gösterilmesi
- Eğitilmiş ML.NET modeliyle gerçek tahmin
- Tahmin etiketi, güven skoru, inference süresi ve dört sınıf skorunun gösterilmesi
- Eksik/bozuk görüntü ve eksik/geçersiz model hatalarının yönetilmesi
- Tahmin sırasında arayüzün kilitlenmemesi ve yinelenen tahminlerin engellenmesi
- Model dosyasının çalışma dizininden bağımsız bulunması

Batch Classification ve CSV Export isteğe bağlı özelliklerdir ve uygulanmamıştır.

## Doğrulanan sonuçlar

- Model test metriği: Micro Accuracy `0,85`, Macro Accuracy `0,85`, Log Loss `0,4327`
- Phase 3 manuel UI doğrulaması: gerçek bir görüntü için `Glass`, `%93,2` güven ve `23,1 ms` inference
- Phase 4 publish UI doğrulaması: gerçek bir görüntü için `Glass`, `%93,2` güven ve cold-start sırasında `789,0 ms` inference
- 40 otomatik test; gerçek model yükleme/tahmin, eşzamanlı kullanım, controller state, cancellation, resource disposal, source-file lock, eksik/geçersiz model ve görüntü senaryolarını kapsar.
- Windows x64 framework-dependent publish çıktısı izole bir dizinde ve farklı working directory ile başlatılmıştır.

## Veri seti

MIT lisanslı TrashNet kullanılmıştır. Dört hedef sınıftan dengeli 400 görüntü; sınıf başına 70 train, 15 validation ve 15 test olacak şekilde ayrılmıştır. Raw görüntüler Git'e eklenmez; yeniden üretilebilir manifest repository'de tutulur. Ayrıntılar için [Veri Seti](docs/DATASET.md) dosyasına bakın.

## Bilinen sınırlamalar

- TrashNet kontrollü arka plan görüntülerinden oluştuğu için gerçek yaşam görüntülerinde domain shift görülebilir.
- Güven skoru, modelin göreli tahmin skorudur; gerçek dünyada kesinlik garantisi değildir.
- Eğitim ve inference CPU tabanlıdır.
- Farklı bir bilgisayarda son kullanıcı doğrulaması henüz yapılmamıştır.
- Çoklu DPI ölçekleri ve fiziksel olarak farklı bir bilgisayar doğrulanmamıştır.
- Nihai teslim ekran görüntüleri ve öğrenci bilgileri Phase 5'te tamamlanacaktır.

## Öğrenci bilgileri

- Ad Soyad: `<ÖĞRENCİ_ADI_SOYADI>`
- Öğrenci Numarası: `<ÖĞRENCİ_NUMARASI>`

## Dokümantasyon

- [Gereksinimler](docs/REQUIREMENTS.md)
- [Mimari](docs/ARCHITECTURE.md)
- [Test Planı](docs/TEST_PLAN.md)
- [QA Raporu](docs/QA_REPORT.md)
- [Kullanıcı Rehberi](docs/USER_GUIDE.md)
- [Veri Seti](docs/DATASET.md)
- [Model Eğitimi](docs/MODEL_TRAINING.md)
- [Model Değerlendirmesi](docs/MODEL_EVALUATION.md)
- [Geliştirme Planı](docs/DEVELOPMENT_PLAN.md)
- [Teslim Kontrol Listesi](docs/SUBMISSION_CHECKLIST.md)
