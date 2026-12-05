# Mimari

## Çözüm yapısı

```text
YMH219-ImageClassifier.sln
├── src/
│   ├── ImageClassifier.App/       Windows Forms sunum ve etkileşim katmanı
│   ├── ImageClassifier.Core/      Tahmin modelleri, sözleşmeler ve servisler
│   └── ImageClassifier.Training/  Veri hazırlama, eğitim ve değerlendirme CLI
├── tests/
│   └── ImageClassifier.Tests/     Otomatik testler
├── dataset/                       Veri seti dokümantasyonu ve manifest
├── models/                        Eğitilmiş model ve metadata
├── samples/                       Lisansı uygun örnek görüntüler
└── docs/                          Proje dokümantasyonu
```

## Proje bağımlılıkları

```text
ImageClassifier.App ────────┐
ImageClassifier.Training ───┼──> ImageClassifier.Core
ImageClassifier.Tests ──────┘
```

`Core`, Windows Forms'a bağımlı değildir. `App` kullanıcı etkileşimini yürütür; `Training` veri hazırlama/eğitim araçlarını içerir; `Tests` arayüzden bağımsız davranışları doğrular.

## Tahmin akışı

```text
Görüntü seçimi
  → ImageFileValidator
  → önizleme ve seçim durumu
  → ClassificationController
  → ImageClassifierService
  → ML.NET PredictionEngine
  → PredictionResult
  → etiket, güven, süre ve sınıf skorları
```

- `ModelPathResolver`, model yolunu uygulamanın çalıştırıldığı dizinden bağımsız olarak çözer.
- `ImageClassifierService`, modeli bir kez yükler ve tekrar kullanır.
- `PredictionEngine` thread-safe olmadığından tahmin erişimi kilit ile korunur.
- `Dispose`, aynı kilidi kullanır; in-flight prediction ile model kaynağının serbest bırakılması yarışmaz.
- `ClassificationController`, Form event handler'ları ile Core servisi arasındaki uygulama akışını yönetir.
- Controller tahmin başında seçili yolun snapshot'ını alır; daha sonraki state değişimleri çalışan tahminin girdisini değiştirmez.
- Form, tahmini arka planda çalıştırarak UI thread'ini serbest bırakır ve işlem sırasında yinelenen tıklamaları engeller.
- Önizleme için görüntü kopyalanır; kaynak dosya kilitli bırakılmaz.

## Temel tipler

### Core

- `IImageClassifier`, `ImageClassifierService`: tahmin sözleşmesi ve ML.NET implementasyonu
- `IImageFileValidator`, `ImageFileValidator`: JPG/JPEG/PNG uzantı, varlık, boyut ve decode doğrulaması
- `ModelPathResolver`: dağıtılmış modelin güvenilir biçimde bulunması
- `PredictionInput`, `PredictionOutput`: ML.NET şema tipleri
- `PredictionResult`, `ClassScore`: UI'dan bağımsız sonuç modelleri
- `ModelLoadException`, `ImagePredictionException`: anlaşılır hata sınırları

### App

- `ClassificationController`: seçili dosya, doğrulama ve asenkron tahmin koordinasyonu
- `Form1`: Windows Forms kontrolleri, durum mesajları ve sonuç gösterimi

### Training

- `DatasetPreparer`, `DatasetManifestStore`, `DatasetLoader`: doğrulama, SHA-256 deduplication, deterministik stratified split ve manifest
- `ModelTrainer`, `ModelEvaluator`, `ModelArtifactLoader`: training, test evaluation, serialization ve loading smoke test

## Model ve skor eşlemesi

Model; preprocessing, label key mapping ve sınıflandırıcıyı tek bir ML.NET ZIP artifact'i içinde taşır. Servis skor etiketlerini model şemasındaki `SlotNames` metadata'sından okur. Metadata bulunamazsa yalnızca bu proje modeline ait belgelenmiş sıra (`Glass`, `Metal`, `Paper`, `Plastic`) kullanılır. Tahmin etiketi dört planlı kategoriden biri değilse sonuç reddedilir.

## Hata yönetimi

- Eksik veya açılamayan model, uygulama başlangıcında kullanıcıya bildirilir; pencere yine açılır ancak tahmin devre dışıdır.
- Eksik, boş, desteklenmeyen veya decode edilemeyen görüntü tahminden önce reddedilir.
- Beklenmeyen ML.NET hataları kullanıcıya teknik stack trace yerine Türkçe bir mesajla iletilir.

## Teknoloji kararları

- `ImageClassifier.App`: `net10.0-windows`
- Diğer projeler: `net10.0`
- `Microsoft.ML`, `Microsoft.ML.Vision`, `Microsoft.ML.TensorFlow`: 6.0.0
- `TensorFlow.NET`: 0.100.2
- `SciSharp.TensorFlow.Redist`: 2.10.0
- `SkiaSharp` ve `SkiaSharp.NativeAssets.Win32`: 3.119.2

Inference için gerekli native/runtime bağımlılıkları `Core` projesinde tutulur; böylece yalnızca Training'e dolaylı biçimde bağımlı kalmadan App çıktısına kopyalanırlar.

## Test ve CI mimarisi

- `ImageClassifier.Tests`, controller testleri için `net10.0-windows` hedefler ve `App`, `Core`, `Training` projelerine referans verir.
- Controller testlerinde fake classifier/validator kullanılabilir; inference testlerinde repository'deki gerçek `models/classifier.zip` kullanılır.
- Preview resource testi, kaynak dosyanın özel erişimle yeniden açılabildiğini doğrular.
- `.github/workflows/windows-ci.yml`, `windows-latest` üzerinde restore, Release build ve Release test çalıştırır; dataset indirme veya model training yapmaz.
