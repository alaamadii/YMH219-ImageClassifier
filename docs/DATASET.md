# Veri Seti

## Seçim kararı

Phase 2 için özgün geliştiricinin yayımladığı **TrashNet (resized)** veri seti seçildi.

- Kaynak: <https://huggingface.co/datasets/garythung/trashnet>
- Özgün repository: <https://github.com/garythung/trashnet>
- Lisans: MIT (dataset kartında açıkça belirtilmiştir)
- İndirilen arşiv: `dataset-resized.zip`
- Arşiv boyutu: 42.834.870 byte
- Arşiv SHA-256: `C060E8ABFE5D6DE0578CA15BE1ED8AD0794A865D333C3473D53D1D9AD6E38B8C`

Kaynak kategoriler doğrudan proje kategorilerine eşlenir: `plastic` → `Plastic`, `paper` → `Paper`, `glass` → `Glass`, `metal` → `Metal`. `cardboard` ve `trash` bu projenin dört sınıflı kapsamına girmediği için indirme sonrasında seçime dahil edilmez.

## Kaynak ve seçilen sayılar

| Kategori | Kaynakta | Seçilen | Train | Validation | Test |
|---|---:|---:|---:|---:|---:|
| Plastic | 482 | 100 | 70 | 15 | 15 |
| Paper | 594 | 100 | 70 | 15 | 15 |
| Glass | 501 | 100 | 70 | 15 | 15 |
| Metal | 410 | 100 | 70 | 15 | 15 |
| Toplam | 1.987 | 400 | 280 | 60 | 60 |

Hazırlama sırasında desteklenmeyen dosya veya çözümlenemeyen görüntü bulunmadı. SHA-256 içerik kontrolünde 3 exact duplicate kaldırıldı. Her sınıftan 100 benzersiz görüntü, sabit seed `219` ile deterministik olarak seçildi.

## Yeniden üretme

```powershell
dotnet run --project src/ImageClassifier.Training -- download `
  --archive .downloads/trashnet-dataset-resized.zip `
  --destination dataset/raw/trashnet

dotnet run --project src/ImageClassifier.Training -- prepare `
  --dataset dataset/raw/trashnet/dataset-resized `
  --manifest dataset/manifest.json `
  --seed 219 `
  --max-per-category 100
```

`dataset/manifest.json`, relative path, normalize edilmiş label, split ve SHA-256 değerini içerir. Raw/prepared görüntüler `.gitignore` ile dışlanır. Aynı içerik hash'i iki split'te bulunamaz.

## Sınırlamalar

TrashNet görüntüleri tek nesnenin açık arka plan üzerinde bulunduğu kontrollü görüntülerdir. Gerçek yaşamda karmaşık arka plan, ezilmiş/kirli atık ve birden fazla nesne olduğunda domain shift beklenir. Exact duplicate denetimi SHA-256 ile yapılır; görsel olarak çok benzer fakat byte düzeyinde farklı near-duplicate görüntüler ayrıca algılanmaz.
