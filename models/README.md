# Models

`classifier.zip`, ML.NET preprocessing pipeline'ını, label mapping'i ve eğitilmiş modeli birlikte taşıyan artifact'tir. `model-info.json`; checksum, boyut, paket/dataset bilgileri, eğitim parametreleri ve gerçek test metriklerini içerir.

- Dosya: `models/classifier.zip`
- Boyut: 22.772.136 byte
- SHA-256: `95D20E26A63330E169BF07C813CDA25CCD57CC19B1ABFB0FADC18D022DEA7022`
- Model version: `1.0.0`
- Sınıflar: `Glass`, `Metal`, `Paper`, `Plastic`

Normal Git checkout model dosyasını da getirir; uygulamayı kullanmak için yeniden eğitim gerekmez. Build sırasında model ve metadata, Windows Forms çıktı dizinindeki `Models/` klasörüne kopyalanır. Uygulama bu kopyayı çalışma dizininden bağımsız olarak bulur.
