# Models

`classifier.zip`, ML.NET pipeline ve label mapping'i birlikte taşıyan model artifact'idir. `model-info.json`; model checksum'ı, boyutu, paket/dataset bilgileri, eğitim parametreleri ve gerçek test metriklerini içerir.

Phase 2 artifact'i repository'de izlenir; 22.772.136 byte ile GitHub'ın tek dosya sınırının güvenli biçimde altındadır.

- Dosya: `models/classifier.zip`
- SHA-256: `95D20E26A63330E169BF07C813CDA25CCD57CC19B1ABFB0FADC18D022DEA7022`
- Model version: 1.0.0

Klonlama sonrasında normal Git checkout model dosyasını da getirir; yeniden eğitim gerekmez. Ayrıntılı gerçek metadata `model-info.json` içindedir. Windows Forms entegrasyonu Phase 3 kapsamındadır.
