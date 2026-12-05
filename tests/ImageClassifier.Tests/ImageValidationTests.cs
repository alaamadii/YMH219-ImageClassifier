using ImageClassifier.Core.Validation;
using SkiaSharp;

namespace ImageClassifier.Tests;

public sealed class ImageValidationTests
{
    [Theory]
    [InlineData("sample.jpg", SKEncodedImageFormat.Jpeg)]
    [InlineData("sample.jpeg", SKEncodedImageFormat.Jpeg)]
    [InlineData("sample.png", SKEncodedImageFormat.Png)]
    public void Valid_supported_images_are_accepted(string fileName, SKEncodedImageFormat format)
    {
        using var temporary = new TemporaryDirectory();
        var path = Path.Combine(temporary.Path, fileName);
        WriteImage(path, format);

        var result = new ImageFileValidator().Validate(path);

        Assert.True(result.IsValid, result.Error);
    }

    [Fact]
    public void Unsupported_extension_is_rejected()
    {
        using var temporary = new TemporaryDirectory();
        var path = Path.Combine(temporary.Path, "sample.gif");
        File.WriteAllText(path, "not relevant");

        var result = new ImageFileValidator().Validate(path);

        Assert.False(result.IsValid);
        Assert.Contains("JPG", result.Error);
    }

    [Fact]
    public void Missing_image_is_rejected()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "missing.png");

        var result = new ImageFileValidator().Validate(path);

        Assert.False(result.IsValid);
        Assert.Contains("bulunamadı", result.Error);
    }

    [Fact]
    public void Empty_image_is_rejected()
    {
        using var temporary = new TemporaryDirectory();
        var path = Path.Combine(temporary.Path, "empty.png");
        File.WriteAllBytes(path, []);

        var result = new ImageFileValidator().Validate(path);

        Assert.False(result.IsValid);
        Assert.Contains("boş", result.Error);
    }

    [Fact]
    public void Corrupted_image_is_rejected()
    {
        using var temporary = new TemporaryDirectory();
        var path = Path.Combine(temporary.Path, "corrupted.jpg");
        File.WriteAllText(path, "not an image");

        var result = new ImageFileValidator().Validate(path);

        Assert.False(result.IsValid);
        Assert.Contains("bozuk", result.Error);
    }

    private static void WriteImage(string path, SKEncodedImageFormat format)
    {
        using var bitmap = new SKBitmap(12, 12);
        bitmap.Erase(new SKColor(30, 100, 180));
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(format, 90);
        using var stream = File.Create(path);
        data.SaveTo(stream);
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(), "ymh219-validation-tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}
