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

## Planlanan temel tipler

Bu tipler Phase 1'de uygulanmamıştır; sonraki aşamalar için tasarım yönüdür:

- `IImageClassifier`: sınıflandırma soyutlaması
- `ImageClassifierService`: ML.NET tahmin işlemleri
- `ImageValidator`: görüntü dosyası doğrulama
- `ModelLoader`: model dosyasını yükleme ve doğrulama
- `ModelInput`, `ModelOutput`, `PredictionResult`: veri modelleri
- `DatasetLoader`, `ModelTrainer`, `ModelEvaluator`: eğitim bileşenleri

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
- Phase 1 paketi: `Microsoft.ML` 6.0.0 stable
- Phase 2 için doğrulanan adaylar: `Microsoft.ML.Vision` ve `Microsoft.ML.ImageAnalytics` 6.0.0

Bu seçim, geliştirme makinesinde yalnızca .NET SDK 10.0.402 bulunması, Windows Forms şablonunun çalışması ve ML.NET 6 paketlerinin `.NET Standard 2.0` üzerinden .NET 10 ile uyumlu olması temelinde yapılmıştır.
