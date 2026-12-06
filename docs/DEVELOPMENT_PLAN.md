# Geliştirme Planı

Son teslim tarihi: **6 Aralık 2026**.

## Phase 1 — Foundation and Compatibility

- [x] Resmi gereksinimler ile proje kararlarını ayır
- [x] Canonical GitHub repository'yi ve geliştirme ortamını doğrula
- [x] Framework ve sabitlenmiş ML.NET paket sürümlerini seç
- [x] Solution, proje bağımlılıkları, dokümantasyon ve `.gitignore` oluştur
- [x] Release restore/build/test sonuçlarını doğrula

## Phase 2 — Dataset and Training Pipeline

- [x] MIT lisanslı, dört sınıfı destekleyen TrashNet veri setini seç
- [x] Bozuk/yinelenen dosyaları tespit et ve gerçek dağılımı kaydet
- [x] Leakage-free train/validation/test ayrımını hazırla
- [x] Kod tabanlı ML.NET eğitim pipeline'ını uygula
- [x] Modeli ayrılmış test verisiyle değerlendir ve artifact/gerçek metrikleri kaydet

## Phase 3 — Core Prediction Service and Windows Forms App

- [x] Model input/output ve prediction result tiplerini oluştur
- [x] Ortak görüntü doğrulama ve model yolu çözümleme servislerini uygula
- [x] `IImageClassifier` ve thread-safe ML.NET implementasyonunu ekle
- [x] Görüntü seçme, `PictureBox` önizleme, asenkron tahmin ve kullanıcı geri bildirimini uygula
- [x] Etiket, güven, inference süresi ve bütün sınıf skorlarını göster
- [x] Eksik/bozuk görüntü ve model senaryolarını ele al
- [x] Gerçek modelle otomatik tahmin testlerini çalıştır
- [x] Gerçek UI üzerinde manuel tahmini doğrula

## Phase 4 — Quality Assurance and Optional Scope Review

- [x] Controller, validator, concurrency, disposal ve resource testlerini genişlet
- [x] Gerçek modelle tekrar ve eşzamanlı prediction davranışını doğrula
- [x] Gerçek Windows Forms UI üzerinde startup, prediction, scores, reset ve missing-model smoke testlerini uygula
- [x] Framework-dependent Windows x64 publish çıktısını izole dizinde doğrula
- [x] Windows tabanlı GitHub Actions workflow'u ekle
- [x] Batch Classification özelliğini bu teslim için kapsam dışında tut (optional)
- [x] CSV Export özelliğini bu teslim için kapsam dışında tut (optional)
- [ ] Çoklu DPI ölçeklerinde insan tarafından görsel doğrulama yap
- [ ] Release paketini fiziksel olarak farklı/temiz bir bilgisayarda doğrula

## Phase 5 — Documentation and Submission

- [x] En az iki gerçek ekran görüntüsünü repository'ye ekle
- [x] README ve kullanıcı rehberinin nihai teslim kontrolünü yap
- [x] Final zorunlu/optional/proje kararı compliance matrix oluştur
- [ ] Öğrenci adı ve numarasını doldur
- [x] Aynı makinede temiz clone/restore/build/test/run doğrulaması yap
- [x] Resmi teslim kontrol listesini teknik kanıtlarla güncelle
- [ ] GitHub repository ve Classroom teslim bağlantısını doğrula
