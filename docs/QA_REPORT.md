# Phase 4 QA Raporu

Tarih: **5 Aralık 2026**
Platform: Windows 10 x64, .NET SDK 10.0.402

## Baseline

Phase 4 değişikliklerinden önce:

- Restore: başarılı; NuGet audit endpoint erişimi için `NU1900` warning
- Release build: başarılı, 0 error, 4 warning (`NU1900` tekrarları)
- Test: 24 passed, 0 failed, 0 skipped

## Bulunan ve düzeltilen sorunlar

1. `ClassificationController`, async closure içinde mutable `SelectedImagePath` property’sini yeniden okuyordu. Yol artık prediction başında snapshot olarak alınır; null validator da constructor'da reddedilir.
2. `ImageClassifierService.Dispose`, çalışan prediction ile aynı synchronization sınırını kullanmıyordu. Dispose ve prediction artık aynı lock ile korunur; disposed kontrolü lock içinde tekrar yapılır.
3. Inference timer lock bekleme ve file read süresini içeriyordu. Image bytes lock öncesinde okunur; ölçüm yalnızca serialized ML.NET prediction bölümünü kapsar.

## Otomatik testler

Genişletilmiş suite sonucu: **40 passed, 0 failed, 0 skipped**.

Yeni coverage:

- Gerçek JPG, JPEG ve PNG doğrulama
- Unsupported, missing, empty ve corrupted image
- Controller select/predict/clear state
- Invalidated selection ve unavailable model
- Pre-cancelled prediction
- Null dependency guard
- Repeated ve concurrent real-model prediction
- Dispose sonrası kullanım
- Preview sonrasında source image file lock bulunmaması

Fake bileşenler yalnızca controller state testlerinde kullanıldı. Model testleri tracked `models/classifier.zip` artifact'ini kullandı.

## Gerçek UI smoke testi

Framework-dependent publish içindeki gerçek uygulama üzerinde doğrulandı:

- Valid model ile pencere açıldı ve “Model hazır” status'u gösterildi.
- Başlangıçta Select enabled; Predict ve Clear disabled gözlendi.
- Image seçimi, PictureBox preview ve Unicode/RTL filename gösterimi gözlendi.
- Gerçek prediction: `Glass`, `%93,2`, cold-start `789,0 ms`.
- Score listesi: Glass `%93,2`, Metal `%5,8`, Plastic `%0,9`, Paper `%0,1`.
- Clear/reset sonrasında label ve süreler `—`, score listesi boş, Predict/Clear disabled oldu.
- Busy durumda process `Responding=True` kaldı ve action düğmeleri disabled gözlendi.
- 400×300 fiziksel resize isteği, mevcut DPI virtualization altında 720×559 minimum fiziksel boyutta sınırlandı.
- Accessibility tree içinde action kontrollerinin Name ve AutomationId değerleri bulundu.

Missing-model testi yalnızca disposable publish kopyasında yapıldı. Pencere açıldı, “Model dosyası bulunamadı” mesajı görüldü ve Predict disabled kaldı. Tracked modelin boyutu test sonrasında yine 22.772.136 byte idi.

## Publish/deployment doğrulaması

Komut:

```powershell
dotnet publish src/ImageClassifier.App/ImageClassifier.App.csproj `
  --configuration Release `
  --runtime win-x64 `
  --self-contained false `
  --output <TEMP_DIRECTORY>
```

Gerçek sonuç:

- 33 file
- 337.918.615 byte
- `Models/classifier.zip`: 22.772.136 byte
- `Models/model-info.json`: 4.195 byte
- `Microsoft.ML.Vision.dll`, `Microsoft.ML.TensorFlow.dll`, `Tensorflow.Binding.dll`, `tensorflow.dll`, `SkiaSharp.dll` ve `libSkiaSharp.dll` mevcut
- App, publish dizininden farklı `%TEMP%` working directory ile başlatıldı
- Window title: `YMH219 — Smart Waste Image Classifier`

Bu yalnızca isolated-directory validation'dır; farklı bir fiziksel bilgisayar testi değildir.

## GitHub Actions

`.github/workflows/windows-ci.yml` PR #4 üzerinde GitHub-hosted `windows-latest` runner ile çalıştı.

- Run: [Windows CI #47556747881](https://github.com/alaamadii/YMH219-ImageClassifier/actions/runs/47556747881)
- Job: `build-and-test`
- Sonuç: başarılı
- Süre: 58 saniye
- Başarılı steps: checkout, .NET SDK install, restore, Release build ve Release test

## Final exact verification

Dokümantasyon tamamlandıktan sonra istenen komutlar aynen çalıştırıldı:

- `dotnet restore YMH219-ImageClassifier.sln`: başarılı; 1 unique `NU1900` warning kaynağı
- `dotnet build YMH219-ImageClassifier.sln --configuration Release`: başarılı; 2 warning, 0 error
- `dotnet test YMH219-ImageClassifier.sln --configuration Release`: 40 passed, 0 failed, 0 skipped

Repository hygiene sonucu: tracked build artifact 0, tracked raw dataset file 0, tracked ZIP model 1 ve `git diff --check` başarılı.

## Unverified senaryolar

- Fiziksel olarak farklı/temiz bir bilgisayarda çalıştırma
- 100%, 125% ve 150% DPI değerlerinin her birinde insan tarafından görsel inceleme
- Tam keyboard-only kullanıcı yolunun insan tarafından uygulanması
- Screen reader ile uçtan uca kullanım
- Kapatma işleminin çok uzun süren aktif prediction ile aynı anda yapılması

## Bilinen sınırlamalar

- NuGet audit endpoint bu ortamda erişilemediği için restore/build sırasında `NU1900` oluşur; package restore ve build tamamlanır.
- Publish framework-dependent olduğundan hedef sistemde uyumlu .NET 10 Desktop Runtime gerekir.
- Publish boyutunun büyük bölümü TensorFlow ve native SkiaSharp runtime/PDB dosyalarıdır.
- Batch Classification ve CSV Export optional kalmıştır ve uygulanmamıştır.

## Phase 5 final evidence

- Baseline Release build: 0 error, 2 `NU1900` warning
- Baseline test: 40 passed, 0 failed, 0 skipped
- Privacy-safe real screenshots: `app-image-selected.png`, `app-prediction-result.png`
- Final real UI: `Glass`, `%69,2`, `705,9 ms`
- Scores: Glass `%69,2`, Metal `%28,5`, Plastic `%1,4`, Paper `%0,9`
- Preview sırasında temporary source image exclusive read/write ile açılabildi; file lock yoktu.
- Clear/reset sonrası selection ve results temizlendi, Predict/Clear disabled oldu.
- Tracked model hash önce/sonra aynı kaldı.
- Final publish: 33 file, 337.918.619 byte
- Valid ve missing-model startup yalnızca isolated publish kopyalarında tekrar doğrulandı.

### Clean-clone doğrulaması

Remote `docs/phase5-final-submission` branch, aynı Windows makinesinde unique `%TEMP%` dizinine klonlandı.

- Doğrulanan commit: `820ec13e6745cb7c46502358ea08878d4f8a989d`
- Restore: başarılı
- Release build: 0 warning, 0 error
- Test: 40 passed, 0 failed, 0 skipped
- Model: 22.772.136 byte
- Screenshot: 2 PNG
- App startup: başarılı; “Model hazır. Sınıflandırmak için bir görüntü seçin.”
- App working directory: clone/publish dizininden farklı `%TEMP%`

Bu sonuç clean-clone kanıtıdır; farklı fiziksel bilgisayar testi değildir.

### Phase 5 final local verification

Clean-clone kanıtı dokümante edildikten sonra repository root'ta exact komutlar tekrar çalıştırıldı:

- `dotnet restore YMH219-ImageClassifier.sln`: başarılı; NuGet audit endpoint için `NU1900`
- `dotnet build YMH219-ImageClassifier.sln --configuration Release`: başarılı; 2 warning, 0 error
- `dotnet test YMH219-ImageClassifier.sln --configuration Release`: 40 passed, 0 failed, 0 skipped
- Tracked build artifact: 0
- Tracked raw dataset file: 0
- Tracked ZIP model: 1
- Absolute machine path match: 0
- Secret pattern match: 0
- Missing relative documentation link: 0
- `git diff --check`: başarılı

Öğrenci adı/numarası sağlanmadığı için final submission blocker olarak kalmaktadır. Classroom submission bu rapor tarafından yapılmış kabul edilmez.
