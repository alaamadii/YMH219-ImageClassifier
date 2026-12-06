# Kullanıcı Rehberi

## Uygulamayı başlatma

Repository kökünde:

```powershell
dotnet restore YMH219-ImageClassifier.sln
dotnet build YMH219-ImageClassifier.sln --configuration Release
dotnet run --project src/ImageClassifier.App/ImageClassifier.App.csproj
```

Build, `models/classifier.zip` dosyasını uygulama çıktısındaki `Models/classifier.zip` konumuna kopyalar. Model bulunamaz veya açılamazsa pencere açılır, durum çubuğunda hata gösterilir ve tahmin düğmesi kullanılamaz.

Windows x64 için framework-dependent publish almak istenirse:

```powershell
dotnet publish src/ImageClassifier.App/ImageClassifier.App.csproj `
  --configuration Release `
  --runtime win-x64 `
  --self-contained false `
  --output <GEÇİCİ_PUBLISH_DİZİNİ>
```

Publish çıktısı .NET 10 Desktop Runtime kurulu bir Windows x64 sistem gerektirir. `Models/` dizini uygulama dosyalarıyla birlikte taşınmalıdır.

## Görüntü sınıflandırma

1. **Görüntü Seç** düğmesine basın.
2. `.jpg`, `.jpeg` veya `.png` bir dosya seçin.
3. Görüntünün önizleme alanında doğru gösterildiğini kontrol edin.
4. **Tahmin Et** düğmesine basın.
5. Sonuç alanındaki kategori, güven skoru, inference süresi ve sınıf skorlarını inceleyin.
6. Yeni bir işlem için **Temizle** düğmesine basın veya başka bir görüntü seçin.

Tahmin arka planda çalışır. İşlem sürerken düğmeler geçici olarak devre dışı bırakılır; böylece aynı tahmin yanlışlıkla birden fazla kez başlatılmaz.

## Sonuçların yorumlanması

- **Tahmin edilen:** En yüksek model skoruna sahip kategori.
- **Güven skoru:** Tahmin edilen sınıfa ait skorun yüzde gösterimi.
- **Inference:** Yalnızca model tahmininin geçen süresi; dosya seçim süresini içermez.
- **Kategori skorları:** `Plastic`, `Paper`, `Glass` ve `Metal` sınıfları için modelin ürettiği skorlar.

Güven skoru modelin göreli güvenidir; gerçek dünyada kesinlik garantisi değildir. Özellikle eğitim verisinden çok farklı arka plan, ışık veya nesne açıları sonucu etkileyebilir.

## Hata durumları

- **Dosya bulunamadı:** Görüntü seçildikten sonra taşınmış veya silinmiş olabilir; yeniden seçin.
- **Desteklenmeyen dosya:** JPG, JPEG veya PNG kullanın.
- **Görüntü açılamadı/bozuk:** Sağlam başka bir dosya seçin.
- **Model bulunamadı:** `models/classifier.zip` dosyasının repository'de bulunduğunu doğrulayın ve projeyi yeniden build edin.
- **Model yüklenemedi:** Artifact bozuk veya uyumsuz olabilir; repository'deki doğrulanmış modeli yeniden alın.

## Doğrulama kaydı

Phase 3 manuel testinde gerçek bir görüntü başarıyla sınıflandırılmıştır:

- Sonuç: `Glass`
- Güven: `%93,2`
- Inference: `23,1 ms`

Phase 4 izole publish testinde uygulama `%TEMP%` working directory üzerinden açılmış ve model bağımsız biçimde bulunmuştur. Cold-start içeren UI testinde `Glass`, `%93,2` ve `789,0 ms` gözlenmiştir. Bu süre donanım, cache ve ilk model çalıştırmasına göre değişebilir.

Final teslim doğrulamasında gerçek TrashNet `glass-sample.jpg` görüntüsü kullanılmıştır:

- Prediction: `Glass`
- Confidence: `%69,2`
- Inference: `705,9 ms`
- Dört score: Glass `%69,2`, Metal `%28,5`, Plastic `%1,4`, Paper `%0,9`

Gerçek seçme ve prediction ekranları için [Final Teslim Raporu](FINAL_SUBMISSION_REPORT.md) belgesine bakın.

Batch Classification ve CSV Export resmi isteğe bağlı özelliklerdir; bu sürümde bulunmaz.
