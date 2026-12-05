# Mimari

## Çözüm yapısı

```text
YMH219-ImageClassifier.sln
├── src/
│   ├── ImageClassifier.App/       Windows Forms sunum katmanı
│   ├── ImageClassifier.Core/      Modeller, sözleşmeler ve uygulama servisleri
│   └── ImageClassifier.Training/  Tekrar üretilebilir eğitim konsol uygulaması
├── tests/
│   └── ImageClassifier.Tests/     Otomatik testler
├── dataset/                       Veri seti edinme ve hazırlama dokümantasyonu
├── models/                        Eğitilmiş model teslim bilgisi
├── samples/                       Lisansı uygun örnek görüntüler
└── docs/                          Proje dokümantasyonu
```

## Proje bağımlılıkları

```text
ImageClassifier.App ────────┐
ImageClassifier.Training ───┼──> ImageClassifier.Core
ImageClassifier.Tests ──────┘
```

- `App`, `Core` üzerinden servislerle çalışacak; Form event handler'larında iş mantığı bulunmayacaktır.
- `Training`, veri hazırlama, eğitim, değerlendirme ve model kaydetme işlemlerini yürütecektir.
- `Tests`, kullanıcı arayüzünden bağımsız davranışları test edecektir.
- `Core`, Windows Forms'a bağımlı olmayacaktır.

## Temel tipler

Phase 2'de `ImageClassifier.Training` içinde uygulanan bileşenler:

- `DatasetPreparer`, `DatasetManifestStore`, `DatasetLoader`: doğrulama, SHA-256 deduplication, deterministik stratified split ve manifest
- `ImageFileValidator`, `CategoryNormalizer`: decode ve kategori doğrulaması
- `ModelTrainer`, `ModelEvaluator`, `ModelArtifactLoader`: training, test evaluation, serialization ve loading smoke test
- `DatasetOptions`, `TrainingOptions`: machine-specific path içermeyen CLI yapılandırması

Phase 3 için planlanan uygulama bileşenleri:

- `IImageClassifier`: sınıflandırma soyutlaması
- `ImageClassifierService`: ML.NET tahmin işlemleri
- `ImageValidator`: görüntü dosyası doğrulama
- `ModelLoader`: model dosyasını yükleme ve doğrulama
- `ModelInput`, `ModelOutput`, `PredictionResult`: veri modelleri

## Tasarım ilkeleri

- Encapsulation
- Abstraction
- Composition
- Single Responsibility
- Separation of Concerns
- Açık hata yönetimi

Gereksiz inheritance eklenmeyecektir. Mimari, sözlü değerlendirmede öğrencinin açıklayabileceği kadar açık tutulacaktır.

## Teknoloji kararı

- `ImageClassifier.App`: `net10.0-windows`
- Diğer projeler: `net10.0`
- `Microsoft.ML` ve `Microsoft.ML.Vision`: 6.0.0
- `TensorFlow.NET`: 0.100.2
- `SciSharp.TensorFlow.Redist`: 2.10.0 CPU native runtime
- `SkiaSharp` ve `SkiaSharp.NativeAssets.Win32`: 3.119.2

Bu seçim, geliştirme makinesinde yalnızca .NET SDK 10.0.402 bulunması, Windows Forms şablonunun çalışması ve ML.NET 6 paketlerinin `.NET Standard 2.0` üzerinden .NET 10 ile uyumlu olması temelinde yapılmıştır.

Training pipeline raw image byte vector → label key mapping → `ImageClassificationTrainer` (`MobilenetV2`) → predicted label value mapping sırasını izler. Model, preprocessing ve label mapping ile birlikte ML.NET ZIP olarak serialize edilir.
