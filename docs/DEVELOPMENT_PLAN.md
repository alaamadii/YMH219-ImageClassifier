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

- [ ] Kullanıcı akışları için ek UI/manual test matrisi uygula
- [ ] Release paketini temiz bir makinede doğrula
- [ ] Erişilebilirlik, DPI ve uzun dosya adı senaryolarını son kez incele
- [ ] Batch Classification gerekip gerekmediğine karar ver (optional)
- [ ] CSV Export gerekip gerekmediğine karar ver (optional)

## Phase 5 — Documentation and Submission

- [ ] En az iki gerçek ekran görüntüsünü repository'ye ekle
- [ ] README ve kullanıcı rehberinin nihai teslim kontrolünü yap
- [ ] Öğrenci adı ve numarasını doldur
- [ ] Temiz clone/restore/build/test/run doğrulaması yap
- [ ] Resmi teslim kontrol listesini tamamla
- [ ] GitHub repository ve Classroom teslim bağlantısını doğrula
