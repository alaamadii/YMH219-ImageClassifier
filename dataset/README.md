# Dataset

Phase 2 için MIT lisanslı TrashNet seçilmiştir. Raw görüntüler repository'ye eklenmez; seçimin tekrar üretilebilmesi için `manifest.json` izlenir. Kaynak, checksum, sayılar ve komutlar için [docs/DATASET.md](../docs/DATASET.md) dosyasına bakın.

## Seçim ölçütleri

- Açık ve belgelenebilir kullanım lisansı
- `Plastic`, `Paper`, `Glass` ve `Metal` sınıflarının bulunması veya güvenilir şekilde türetilebilmesi
- Ders projesine uygun, makul indirme ve eğitim boyutu
- Yeterli ve olabildiğince dengeli sınıf dağılımı
- Bozuk, yinelenen veya yanlış etiketlenmiş görüntüleri denetleyebilme
- Aynı veya neredeyse aynı görüntüleri farklı ayrımlara koymadan train/validation/test setleri oluşturabilme
- Kaynağın, lisansın ve hazırlama adımlarının yeniden üretilebilir şekilde belgelenebilmesi

## Planlanan yerel yapı

```text
dataset/
├── raw/
├── train/
├── validation/
└── test/
```

Görüntüler boyutları ve lisans koşulları nedeniyle varsayılan olarak Git'e eklenmez. Veri seti seçildikten sonra indirme ve doğrulama yöntemi bu dosyada açıklanacaktır.
