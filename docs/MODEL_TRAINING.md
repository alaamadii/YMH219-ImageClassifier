# Model Eğitimi

## Teknik kararlar

- Framework: .NET 10 (`net10.0`)
- `Microsoft.ML`: 6.0.0
- `Microsoft.ML.Vision`: 6.0.0
- `TensorFlow.NET`: 0.100.2
- CPU native runtime: `SciSharp.TensorFlow.Redist` 2.10.0
- Görüntü decode doğrulaması: `SkiaSharp` ve `SkiaSharp.NativeAssets.Win32` 3.119.2
- Architecture: `MobilenetV2`
- Seed: 219
- Epoch: 10
- Batch size: 10
- Learning rate: 0.01
- Donanım yolu: CPU

`Microsoft.ML.ImageAnalytics` 6.0.0 uyumluluk açısından doğrulandı, ancak uygulanan pipeline görüntü byte dizilerini doğrudan verdiği için gerekli değildir ve speculative dependency olarak eklenmemiştir.

`Microsoft.ML.Vision` içindeki `ImageClassificationTrainer`, TensorFlow tabanlı transfer learning uygular. Makinede CUDA Toolkit yoktur ve algılanan GPU 4 GB VRAM'e sahiptir; bu nedenle CPU runtime seçilmiştir. Native smoke test gerçek TensorFlow `2.10.0` ile başarıyla çalıştırılmıştır.

## Komutlar

Native runtime kontrolü:

```powershell
dotnet run --project src/ImageClassifier.Training -- runtime-smoke
```

Eğitim:

```powershell
dotnet run --project src/ImageClassifier.Training --configuration Release -- train `
  --dataset dataset/raw/trashnet/dataset-resized `
  --manifest dataset/manifest.json `
  --model models/classifier.zip `
  --workspace training-artifacts/workspace `
  --evaluation training-artifacts/evaluation.json `
  --model-info models/model-info.json `
  --seed 219 --epochs 10 --batch-size 10 --learning-rate 0.01
```

Pipeline yalnızca `train` split'iyle fit edilir. `validation` split'i trainer'a validation set olarak verilir. Nihai metrikler sadece dokunulmamış `test` split'inden hesaplanır. Validation/test üzerinde augmentation yapılmaz.

## Native runtime notu

ML.NET ilk çalıştırmada official MobileNetV2 `.meta` dosyasını Microsoft kaynağından kullanıcı temp cache'ine indirir. Yavaş bağlantıda trainer'ın kısa indirme zaman aşımı görülebilir; dosya cache'e alındıktan sonra eğitim internet bağlantısına ihtiyaç duymaz. Native paket Windows x64 TensorFlow 2.10.0 CPU runtime'ını sağlar.
