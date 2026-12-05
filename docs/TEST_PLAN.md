# Phase 4 Test Planı

Bu plan, resmi zorunlu uygulama akışını ve Phase 3'te eklenen proje kararlarını doğrular. Batch Classification ve CSV Export optional olduğu için test kapsamına alınmamıştır.

## Otomatik test matrisi

| ID | Alan | Senaryo | Beklenen sonuç | Yöntem |
|---|---|---|---|---|
| VAL-01 | Image validation | Geçerli JPG/JPEG/PNG | Kabul edilir | Üretilen gerçek image dosyaları |
| VAL-02 | Image validation | Eksik, boş, corrupted veya unsupported image | Türkçe validation hatası | Unit test |
| MOD-01 | Model | Eksik/corrupted model | `ModelLoadException` | Unit test |
| MOD-02 | Model | Gerçek artifact yükleme ve prediction | Dört kategoriden biri, dört score | Integration test |
| MOD-03 | Model | Tek instance ile repeated/concurrent prediction | Bütün çağrılar geçerli sonuç verir | Integration test |
| MOD-04 | Lifecycle | Dispose sonrası prediction | `ObjectDisposedException` | Unit/integration test |
| CTRL-01 | Controller | Select → Predict → Clear | State doğru geçiş yapar | Fake classifier/validator |
| CTRL-02 | Controller | Model unavailable | Prediction kapalı, açık hata | Fake validator |
| CTRL-03 | Controller | Selection sonrası image geçersizleşir | State temizlenir, classifier çağrılmaz | Fake classifier/validator |
| CTRL-04 | Controller | Pre-cancelled request | Classifier çağrılmaz | Cancellation test |
| UI-RES-01 | Preview | Preview source file lock | Dosya exclusive açılabilir | App resource regression testi |

## UI smoke matrisi

| ID | Senaryo | Kanıt |
|---|---|---|
| UI-01 | Valid model startup | Status: “Model hazır…” |
| UI-02 | Başlangıç action state | Select enabled; Predict/Clear disabled |
| UI-03 | Image selection ve preview | PictureBox content ve selected filename gözlendi |
| UI-04 | Prediction sonucu | Label, confidence, duration ve dört score gözlendi |
| UI-05 | Clear/reset | Sonuçlar `—`, liste boş, Predict/Clear disabled |
| UI-06 | Missing model | Pencere açık, Türkçe hata, Predict disabled |
| UI-07 | Unicode/RTL filename | Seçili dosya label'ında doğru gösterim |
| UI-08 | Minimum size | Daha küçük resize isteği minimum boyutta sınırlandı |
| UI-09 | Busy responsiveness | Process responding, action buttons geçici disabled |

## Publish matrisi

- Framework-dependent, `win-x64`, Release publish
- Model ve metadata varlık/boyut kontrolü
- ML.NET Vision, TensorFlow binding/native ve SkiaSharp managed/native kontrolü
- Publish klasöründen farklı working directory ile startup
- İzole kopyada missing-model startup

## Kabul ölçütleri

- Release build: 0 error
- Automated tests: 0 failed
- Gerçek prediction: dört kategoriden biri
- Model dosyası tracked artifact ile aynı boyutta
- Repository hygiene ve `git diff --check`: başarılı
- Unverified maddeler açıkça raporlanmış
