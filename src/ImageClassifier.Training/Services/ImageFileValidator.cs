using SkiaSharp;

namespace ImageClassifier.Training.Services;

public sealed record ImageValidationResult(bool IsValid, string? Error = null);

public static class ImageFileValidator
{
    private static readonly HashSet<string> SupportedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png" };

    public static bool IsSupportedExtension(string path) => SupportedExtensions.Contains(Path.GetExtension(path));

    public static ImageValidationResult Validate(string path)
    {
        if (!File.Exists(path))
            return new(false, "Dosya bulunamadı.");

        if (!IsSupportedExtension(path))
            return new(false, "Desteklenmeyen dosya uzantısı.");

        try
        {
            using var stream = File.OpenRead(path);
            using var codec = SKCodec.Create(stream);
            if (codec is null || codec.Info.Width <= 0 || codec.Info.Height <= 0)
                return new(false, "Görüntü çözümlenemedi.");

            return new(true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return new(false, exception.Message);
        }
    }
}
