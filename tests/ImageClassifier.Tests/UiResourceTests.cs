using System.Reflection;
using System.Drawing;
using ImageClassifier.App;
using SkiaSharp;

namespace ImageClassifier.Tests;

public sealed class UiResourceTests
{
    [Fact]
    public void Preview_image_does_not_keep_source_file_locked()
    {
        var root = Path.Combine(Path.GetTempPath(), "ymh219-preview-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        var imagePath = Path.Combine(root, "preview.png");

        try
        {
            WriteImage(imagePath);
            var loader = typeof(Form1).GetMethod(
                "LoadImageWithoutLock",
                BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(loader);

            using var preview = Assert.IsAssignableFrom<Image>(loader.Invoke(null, [imagePath]));
            using var exclusiveAccess = File.Open(
                imagePath,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.None);

            Assert.True(exclusiveAccess.CanWrite);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static void WriteImage(string path)
    {
        using var bitmap = new SKBitmap(16, 16);
        bitmap.Erase(new SKColor(50, 120, 190));
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 90);
        using var stream = File.Create(path);
        data.SaveTo(stream);
    }
}
