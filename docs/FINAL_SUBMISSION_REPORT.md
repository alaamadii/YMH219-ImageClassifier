# Final Teslim Raporu

Tarih: **6 Aralık 2026**

## Proje özeti

`YMH219-ImageClassifier`, YMH 219 Nesne Tabanlı Programlama dersi için C#, Windows Forms ve ML.NET ile geliştirilmiş gerçek bir görüntü sınıflandırma uygulamasıdır. Proje kararı olan Smart Waste konsepti kapsamında `Plastic`, `Paper`, `Glass` ve `Metal` sınıfları kullanılır.

## Öğrenci bilgisi durumu

- Ad Soyad: `<ÖĞRENCİ_ADI_SOYADI>`
- Öğrenci Numarası: `<ÖĞRENCİ_NUMARASI>`
- Durum: **Teslim blocker — kullanıcı tarafından gerçek bilgiler henüz sağlanmadı.**

## Resmi zorunlu gereksinim matrisi

| Resmi gereksinim | Durum | Uygulama konumu | Doğrulama kanıtı |
|---|---|---|---|
| Repository adı `YMH219-ImageClassifier` | Tamamlandı | Repository root | Canonical GitHub repository ve Git history |
| Visual Studio, C#/.NET, ML.NET ve Windows Forms | Tamamlandı | Solution ve `src/` projeleri | Release build ve Windows CI |
| Model Builder veya kod ile gerçek model training | Tamamlandı | `ImageClassifier.Training` | `MODEL_TRAINING.md`, tracked model artifact |
| En az iki etiketli kategori | Tamamlandı | Dört TrashNet kategorisi | `DATASET.md`, manifest |
| Cihazdan image seçme | Tamamlandı | `Form1`, `ClassificationController` | `app-image-selected.png` |
| Seçilen image'ı `PictureBox` içinde gösterme | Tamamlandı | `Form1` | `app-image-selected.png` |
| Tahmin edilen kategoriyi UI'da gösterme | Tamamlandı | `Form1` | `app-prediction-result.png` |
| Mümkünse güven skoru gösterme | Tamamlandı | `PredictionResult`, `Form1` | `%69,2` gerçek UI sonucu |
| Geçersiz image ve model için error handling | Tamamlandı | Core validation/exceptions ve App startup | Automated tests, `QA_REPORT.md` |
| Küçük model ve makul dataset | Tamamlandı | 22.772.136 byte model, 400 image alt kümesi | Model metadata ve `DATASET.md` |
| README'de dataset, training environment, CPU/GPU ve category count | Tamamlandı | `README.md` | Final README audit |
| Kaynak kod repository'de ve build edilebilir | Tamamlandı | Solution | Local Release build ve Windows CI |
| Build/IDE output `.gitignore` ile dışlanmalı | Tamamlandı | `.gitignore` | Repository hygiene audit |
| README amaç, teknoloji, kullanım, özellik, iki gerçek screenshot, sınırlama ve öğrenci bilgisi içermeli | Kısmi | `README.md` | Bütün başlıklar ve screenshots mevcut; gerçek öğrenci bilgileri eksik |
| Gerçek geliştirme sürecini gösteren commit history | Tamamlandı | Git history ve PR #1–#4 | Phase bazlı commits ve pull requests |

Zorunlu teknik işlevler tamamlanmıştır. Tek resmi içerik blocker'ı öğrenci adı ve numarasının placeholder olarak kalmasıdır.

## Resmi optional özellikler

| Optional özellik | Durum | Not |
|---|---|---|
| Üç veya daha fazla kategori | Uygulandı | Dört kategori kullanılır |
| Bütün sınıf skorlarını listeleme | Uygulandı | Dört skor UI'da gösterilir |
| Klasördeki görüntüleri batch classification | Uygulanmadı | Zorunlu değildir |
| Sonuçları dosyaya kaydetme / CSV Export | Uygulanmadı | Zorunlu değildir |

## Proje kararları

- Smart Waste konsepti
- `Plastic`, `Paper`, `Glass`, `Metal` sınıfları
- `App`, `Core`, `Training`, `Tests` katmanları
- Code-based reproducible training
- xUnit automated tests ve Windows CI
- Türkçe kullanıcı/dokümantasyon metni, İngilizce technical names
- Ayrıntılı `docs/` yapısı

Bu kararlar resmi zorunluluk olarak sunulmamaktadır.

## Final gerçek UI kanıtı

![Seçilen image ve preview](images/app-image-selected.png)

![Gerçek prediction sonucu](images/app-prediction-result.png)

- Kaynak: local ignored TrashNet test image `glass/glass158.jpg`
- Geçici güvenli filename: `glass-sample.jpg`
- Prediction: `Glass`
- Confidence: `%69,2`
- Inference: `705,9 ms` cold-start
- Scores: Glass `%69,2`, Metal `%28,5`, Plastic `%1,4`, Paper `%0,9`
- Kaynak raw image repository'ye eklenmemiştir.

## Model ve dataset kanıtı

- Dataset: MIT lisanslı TrashNet
- Seçilen: 400 unique image
- Split: 280 train / 60 validation / 60 test
- Micro/Macro Accuracy: `0,85 / 0,85`
- Log Loss: `0,43266154`
- Model: `MobilenetV2`, CPU training
- Model SHA-256: `95D20E26A63330E169BF07C813CDA25CCD57CC19B1ABFB0FADC18D022DEA7022`

## Phase 5 doğrulaması

- Baseline: restore başarılı; Release build 0 error; 40/40 test passed
- Screenshot source file preview sırasında exclusive yeniden açılabildi
- Clear/reset ve tracked model checksum doğrulandı
- Windows x64 framework-dependent publish: 33 file, 337.918.619 byte
- Publish başka working directory üzerinden başlatıldı
- Missing model yalnızca isolated disposable publish kopyasında test edildi
- GitHub repository public ve default branch `main`
- Remote Phase 5 branch clean clone commit: `820ec13e6745cb7c46502358ea08878d4f8a989d`
- Clean clone restore başarılı; Release build 0 warning/0 error; test 40 passed
- Clean clone app, farklı working directory ile açıldı ve “Model hazır” status'u gösterdi
- Final local Release build: 2 `NU1900` warning, 0 error
- Final local test: 40 passed, 0 failed, 0 skipped
- Hygiene: 0 tracked build artifact, 0 tracked raw image, 0 absolute path, 0 secret pattern, 0 broken relative link

## Açık blocker ve dış teslim işlemleri

- Gerçek öğrenci adı ve numarası doldurulmalı.
- Bu Phase 5 PR merge edilmelidir.
- Classroom/repository bağlantısı kullanıcı tarafından gönderilmelidir.
- Fiziksel olarak farklı bir bilgisayar doğrulaması yapılmadı.

Batch Classification ve CSV Export optional kalmıştır ve uygulanmamıştır.
