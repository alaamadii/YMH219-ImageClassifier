# Gereksinimler

Bu belge, `EkOdev7_MLNET_Foyu.pdf` içindeki resmi gereksinimler ile ekibin geliştirme kararlarını birbirinden ayırır.

## Resmi zorunlu gereksinimler

- Repository adı `YMH219-ImageClassifier` olmalıdır.
- Uygulama Visual Studio, C#/.NET, ML.NET ve Windows Forms kullanmalıdır.
- ML.NET Model Builder veya kod kullanılarak gerçek bir model eğitilmelidir.
- Etiketli görüntü veri setinde en az iki kategori bulunmalıdır.
- Kullanıcı cihazından bir görüntü seçebilmelidir.
- Seçilen görüntü bir `PictureBox` içinde gösterilmelidir.
- Tahmin edilen kategori arayüzde gösterilmelidir.
- Güven skoru mümkünse gösterilmelidir; föy bunu koşulsuz bir zorunluluk olarak ifade etmez.
- Geçersiz/bulunamayan dosya ve model durumlarında hata yönetimi uygulanmalıdır.
- Küçük bir model ve makul boyutlu veri seti tercih edilmelidir.
- Veri seti, eğitim ortamı, CPU/GPU ve kategori sayısı README içinde belirtilmelidir.
- Kaynak kod repository içinde ve derlenebilir olmalıdır.
- `bin/`, `obj/`, `.vs/` gibi klasörler `.gitignore` ile dışlanmalıdır.
- README; amaç, teknolojiler, çalıştırma adımları, temel özellikler, en az iki gerçek ekran görüntüsü, sınırlamalar/geliştirme notları ve öğrenci bilgilerini içermelidir.
- Commit geçmişi gerçek geliştirme sürecini göstermelidir.

## Resmi isteğe bağlı geliştirmeler

- Üç veya daha fazla kategori
- Bütün sınıfların güven skorlarını listeleme
- Bir klasördeki görüntüleri toplu sınıflandırma
- Tahmin sonuçlarını dosyaya kaydetme

## Proje kararlarımız

Bunlar öğretmenin zorunlu tuttuğu maddeler değildir:

- Konsept: Smart Waste Image Classifier
- Hedef sınıflar: `Plastic`, `Paper`, `Glass`, `Metal`
- Eğitim kodunun kullanıcı uygulamasından ayrılması
- `App`, `Core`, `Training` ve `Tests` projelerinden oluşan katmanlı çözüm
- Kod tabanlı ve tekrar üretilebilir eğitim yaklaşımının öncelikli değerlendirilmesi
- xUnit testleri
- Batch Classification ve CSV Export'un zorunlu işlevlerden sonra uygulanması
- README dışında ayrıntılı `docs/` belgeleri
- Türkçe dokümantasyon ve İngilizce teknik adlandırmalar

## Phase 1 kapsam dışı

- Veri seti indirme
- Model eğitimi ve değerlendirmesi
- Tahmin servisi
- Nihai Windows Forms tasarımı
- Batch Classification ve CSV Export
- Gerçek model metrikleri
