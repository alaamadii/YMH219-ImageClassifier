# Model Değerlendirmesi

Bu sonuçlar 4 Aralık 2026 tarihinde yalnızca dokunulmamış `test` split'i üzerinde çalışan gerçek Phase 2 modelinden alınmıştır. Uydurma veya beklenen metrik kullanılmamıştır.

Değerlendirme komutu:

```powershell
dotnet run --project src/ImageClassifier.Training --configuration Release -- evaluate `
  --model models/classifier.zip `
  --dataset dataset/raw/trashnet/dataset-resized `
  --manifest dataset/manifest.json `
  --output training-artifacts/evaluation.json `
  --seed 219
```

## Gerçek sonuçlar

- Test görüntüsü: 60 (her sınıftan 15)
- Micro Accuracy: 0,8500
- Macro Accuracy: 0,8500
- Log Loss: 0,43266154
- Log Loss Reduction: 0,68790067
- Training duration: 9,283 saniye
- Evaluation duration: 2,702 saniye
- Yaklaşık tek görüntü inference: 19,842 ms (warm-up sonrası 10 ölçüm ortalaması)
- Model boyutu: 22.772.136 byte (yaklaşık 21,72 MiB)
- Seed: 219
- Architecture: `MobilenetV2`
- Epoch / batch size / learning rate: 10 / 10 / 0,01

### Sınıf bazında

| Sınıf | Support | Precision | Recall | F1 |
|---|---:|---:|---:|---:|
| Plastic | 15 | 0,7000 | 0,9333 | 0,8000 |
| Paper | 15 | 0,9333 | 0,9333 | 0,9333 |
| Glass | 15 | 0,8571 | 0,8000 | 0,8276 |
| Metal | 15 | 1,0000 | 0,7333 | 0,8462 |

### Confusion matrix

Satırlar gerçek, sütunlar tahmin edilen sınıftır.

| Actual \ Predicted | Plastic | Paper | Glass | Metal |
|---|---:|---:|---:|---:|
| Plastic | 14 | 1 | 0 | 0 |
| Paper | 1 | 14 | 0 | 0 |
| Glass | 3 | 0 | 12 | 0 |
| Metal | 2 | 0 | 2 | 11 |

En düşük recall `Metal` sınıfında görülmüştür (0,7333); dört metal görüntüsü Plastic veya Glass olarak tahmin edilmiştir. Split dengeli, exact duplicate içermiyor ve bozuk görüntü bulunmuyor. Validation accuracy 10 epoch sonunda yaklaşık 0,8667 iken test accuracy 0,85'tir; bu sonuçlar yeniden eğitim gerektiren açık bir pipeline hatası göstermediğinden sırf metriği yükseltmek için tekrar eğitim yapılmamıştır.

Model loading smoke test gerçek bir test görüntüsünde başarıyla çalışmış ve `Plastic` tahmini üretmiştir. Windows Forms entegrasyonu Phase 3'te tamamlanmış; Phase 4 ve Phase 5'te gerçek UI, automated tests, publish ve CI ile doğrulanmıştır.
