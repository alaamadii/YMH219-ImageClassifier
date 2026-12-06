# YMH219 Image Classifier

YMH 219 Nesne Tabanlı Programlama dersi için C#, Windows Forms ve ML.NET ile geliştirilen bir görüntü sınıflandırma projesidir. Proje kararı olarak uygulama, atık görüntülerini `Plastic`, `Paper`, `Glass` ve `Metal` kategorilerinden birine ayıran bir **Smart Waste Image Classifier** olarak uygulanmıştır.

> Durum: Zorunlu uygulama, gerçek model, test, CI, publish doğrulaması ve teslim ekran görüntüleri tamamlandı. Öğrenci adı/numarası henüz sağlanmadığı için placeholder olarak tutulmaktadır; Classroom gönderimi kullanıcı tarafından yapılmalıdır.

## Gerçek uygulama ekranları

Seçilen TrashNet test görüntüsü, kaynak dosya Git'e eklenmeden geçici ve güvenli `glass-sample.jpg` adıyla kullanılmıştır.

![Görüntü seçimi ve PictureBox önizleme](docs/images/app-image-selected.png)

*Görüntü seçildikten sonra gerçek Windows Forms önizlemesi ve tahmine hazır durum.*

![Gerçek ML.NET tahmin sonucu](docs/images/app-prediction-result.png)

*Takip edilen `classifier.zip` modeliyle gerçek sonuç: Glass, %69,2 güven, 705,9 ms cold-start inference ve dört kategori skoru.*

## Temel özellikler

- Kullanıcının cihazından JPG, JPEG veya PNG seçme
- Görüntüyü en-boy oranını koruyarak `PictureBox` içinde gösterme
- Eğitilmiş gerçek ML.NET modeliyle asenkron prediction
- Tahmin etiketi, güven skoru, inference süresi ve dört sınıf skorunu gösterme
- Eksik/bozuk görüntü ve eksik/geçersiz model için Türkçe hata yönetimi
- Clear/reset, duplicate prediction önleme ve UI responsiveness
- Modeli çalışma dizininden bağımsız bulma
- Kaynak görüntüyü preview sonrasında kilitli bırakmama

Batch Classification ve CSV Export resmi optional özelliklerdir ve uygulanmamıştır.

## Teknolojiler ve sabitlenmiş sürümler

- C# / .NET SDK `10.0.402`
- `net10.0` ve Windows Forms için `net10.0-windows`
- `Microsoft.ML` `6.0.0`
- `Microsoft.ML.Vision` `6.0.0`
- `Microsoft.ML.TensorFlow` `6.0.0`
- `SciSharp.TensorFlow.Redist` `2.10.0`
- `TensorFlow.NET` `0.100.2`
- `SkiaSharp` ve `SkiaSharp.NativeAssets.Win32` `3.119.2`
- xUnit `2.9.3`, `Microsoft.NET.Test.Sdk` `17.14.1`, `coverlet.collector` `6.0.4`

`Microsoft.ML.ImageAnalytics` kullanılan byte-array pipeline için gerekli olmadığı için eklenmemiştir.

## Veri seti

- Kaynak: [TrashNet](https://github.com/garythung/trashnet)
- Dataset kartı: [Hugging Face TrashNet](https://huggingface.co/datasets/garythung/trashnet)
- Lisans: MIT
- Kaynak hedef kategori görüntüleri: 1.987
- Seçilen dengeli alt küme: 400 benzersiz görüntü
- Train: 280 — sınıf başına 70
- Validation: 60 — sınıf başına 15
- Test: 60 — sınıf başına 15
- Exact duplicate kaldırılan: 3

Raw görüntüler `.gitignore` ile dışlanır. `dataset/manifest.json` relative path, label, split ve SHA-256 bilgilerini taşır.

## Eğitim ortamı ve gerçek model sonuçları

- İşletim sistemi: Windows 10 x64
- Eğitim: CPU tabanlı
- Algılanan GPU: NVIDIA GeForce RTX 3050 Laptop GPU, 4 GB VRAM
- CUDA Toolkit: kurulu değil
- Architecture: `MobilenetV2`
- Seed / epoch / batch size / learning rate: `219 / 10 / 10 / 0,01`
- Micro Accuracy: `0,8500`
- Macro Accuracy: `0,8500`
- Log Loss: `0,43266154`
- Test görüntüsü: 60
- Model boyutu: 22.772.136 byte
- Model SHA-256: `95D20E26A63330E169BF07C813CDA25CCD57CC19B1ABFB0FADC18D022DEA7022`

Ayrıntılı ve sınıf bazlı sonuçlar [Model Değerlendirmesi](docs/MODEL_EVALUATION.md) belgesindedir.

## Kurulum, derleme ve çalıştırma

Windows üzerinde `global.json` ile uyumlu .NET 10 SDK kurulu olmalıdır.

```powershell
git clone https://github.com/alaamadii/YMH219-ImageClassifier.git
cd YMH219-ImageClassifier
dotnet restore YMH219-ImageClassifier.sln
dotnet build YMH219-ImageClassifier.sln --configuration Release
dotnet test YMH219-ImageClassifier.sln --configuration Release
dotnet run --project src/ImageClassifier.App/ImageClassifier.App.csproj
```

Build sırasında `models/classifier.zip` ve `models/model-info.json`, App çıktısındaki `Models/` dizinine kopyalanır. Uygulamayı kullanmak için yeniden training gerekmez.

## Kullanım

1. **Görüntü Seç** ile `.jpg`, `.jpeg` veya `.png` seçin.
2. `PictureBox` önizlemesini kontrol edin.
3. **Tahmin Et** düğmesine basın.
4. Kategori, güven, inference ve bütün sınıf skorlarını inceleyin.
5. **Temizle** ile seçimi ve sonucu sıfırlayın.

Model bulunamazsa pencere açılır, açık bir Türkçe hata gösterilir ve prediction devre dışı kalır. Desteklenmeyen, boş, bozuk, bulunamayan veya seçimden sonra silinen görüntüler prediction öncesinde reddedilir.

## Mimari

```text
ImageClassifier.App ────────┐
ImageClassifier.Training ───┼──> ImageClassifier.Core
ImageClassifier.Tests ──────┘
```

- `App`: Windows Forms UI ve interaction orchestration
- `Core`: validation, model path resolution ve thread-safe prediction service
- `Training`: dataset preparation, training ve evaluation CLI
- `Tests`: controller, validation, resource ve gerçek model integration testleri

## Doğrulama özeti

- 40 automated test: 40 passed, 0 failed, 0 skipped
- Windows GitHub Actions restore/build/test: başarılı
- Real UI prediction: `Glass`, `%69,2`, `705,9 ms`
- Framework-dependent `win-x64` publish: 33 dosya, 337.918.619 byte
- Publish, kendi dizininden farklı working directory ile başlatıldı
- Missing-model davranışı yalnızca disposable publish kopyasında doğrulandı
- Repository model checksum'u doğrulama sonrasında değişmedi
- Remote Phase 5 branch unique temporary dizine clean clone edildi: restore/build/test ve app startup başarılı

## Bilinen sınırlamalar

- TrashNet kontrollü arka plan kullandığından gerçek yaşam görüntülerinde domain shift görülebilir.
- Güven skoru göreli model çıktısıdır; gerçek dünya kesinliği garantisi değildir.
- Framework-dependent publish hedef makinede .NET 10 Desktop Runtime gerektirir.
- Fiziksel olarak farklı bir bilgisayarda test yapılmadı.
- Çoklu DPI, tam keyboard-only ve screen reader akışları insan tarafından uçtan uca doğrulanmadı.
- Batch Classification ve CSV Export uygulanmadı; bunlar resmi optional geliştirmelerdir.

## Öğrenci bilgileri

- Ad Soyad: `<ÖĞRENCİ_ADI_SOYADI>`
- Öğrenci Numarası: `<ÖĞRENCİ_NUMARASI>`

Bu bilgiler sağlanmadan resmi teslim tamamen hazır kabul edilmemelidir.

## Dokümantasyon

- [Final Teslim Raporu](docs/FINAL_SUBMISSION_REPORT.md)
- [Gereksinimler](docs/REQUIREMENTS.md)
- [Mimari](docs/ARCHITECTURE.md)
- [Kullanıcı Rehberi](docs/USER_GUIDE.md)
- [Test Planı](docs/TEST_PLAN.md)
- [QA Raporu](docs/QA_REPORT.md)
- [Veri Seti](docs/DATASET.md)
- [Model Eğitimi](docs/MODEL_TRAINING.md)
- [Model Değerlendirmesi](docs/MODEL_EVALUATION.md)
- [Geliştirme Planı](docs/DEVELOPMENT_PLAN.md)
- [Teslim Kontrol Listesi](docs/SUBMISSION_CHECKLIST.md)
