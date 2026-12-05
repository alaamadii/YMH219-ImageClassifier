using SkiaSharp;

namespace ImageClassifier.Core.Validation;

public sealed class ImageFileValidator : IImageFileValidator
{
    private static readonly HashSet<string> SupportedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png" };

    public bool IsSupportedExtension(string path) =>
        !string.IsNullOrWhiteSpace(path) && SupportedExtensions.Contains(Path.GetExtension(path));

    public ImageValidationResult Validate(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return new(false, "Görüntü dosyası seçilmedi.");
        if (!File.Exists(path))
            return new(false, "Görüntü dosyası bulunamadı.");
        if (!IsSupportedExtension(path))
            return new(false, "Yalnızca JPG, JPEG ve PNG dosyaları desteklenir.");

        try
        {
            var file = new FileInfo(path);
            if (file.Length == 0)
                return new(false, "Görüntü dosyası boş.");

            using var stream = File.OpenRead(path);
            using var codec = SKCodec.Create(stream);
            if (codec is null || codec.Info.Width <= 0 || codec.Info.Height <= 0)
                return new(false, "Görüntü dosyası bozuk veya çözümlenemiyor.");

            return new(true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return new(false, $"Görüntü dosyası okunamadı: {exception.Message}");
        }
    }
}
