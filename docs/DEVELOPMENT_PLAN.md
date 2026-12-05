# Geliştirme Planı

Son teslim tarihi: **6 Aralık 2026**.

## Phase 1 — Foundation and Compatibility

- [x] Resmi gereksinimler ile proje kararlarını ayır
- [x] Canonical GitHub repository'yi klonla ve `origin` adresini doğrula
- [x] Yerel SDK, Windows Forms şablonu ve sistem mimarisini incele
- [x] Hedef framework ve ML.NET paket sürümlerini seç
- [x] Solution ve proje bağımlılıklarını oluştur
- [x] Başlangıç dokümantasyonunu ve `.gitignore` dosyasını ekle
- [x] Release restore/build/test sonuçlarını doğrula
- [x] Phase 1 commit'ini oluştur

## Phase 2 — Dataset and Training Pipeline

- [x] Lisansı açık, dört sınıfı destekleyen TrashNet veri setini seç
- [x] Bozuk ve yinelenen dosyaları tespit et
- [x] Sınıf dağılımını gerçek sayılarla kaydet
- [x] Train/validation/test ayrımını veri sızıntısı olmadan hazırla
- [x] TensorFlow CPU runtime gereksinimini ve sürümünü doğrula
- [x] ML.NET kod tabanlı eğitim pipeline'ını uygula
- [x] Modeli yalnızca ayrılmış test verisiyle değerlendir
- [x] Model ve gerçek metrikleri kaydet

## Phase 3 — Core Application

- Model input/output ve prediction result tiplerini oluştur
- Görüntü doğrulama ve model yükleme servislerini uygula
- `IImageClassifier` ve ML.NET implementasyonunu ekle
- Windows Forms arayüzünde görüntü seçme, `PictureBox`, tahmin ve kullanıcı geri bildirimini uygula
- Eksik veya bozuk dosya/model senaryolarını ele al

## Phase 4 — Optional Features and QA

- Bütün sınıf skorları
- Batch Classification
- CSV Export
- Unit/integration/manual UI testleri
- Release build ve farklı bilgisayarda çalıştırma doğrulaması

## Phase 5 — Documentation and Submission

- Gerçek ekran görüntülerini ekle
- README ve kullanıcı rehberini tamamla
- Dataset, eğitim ortamı ve gerçek değerlendirme sonuçlarını belgele
- Öğrenci adı ve numarasını doldur
- Resmi teslim listesini doğrula
