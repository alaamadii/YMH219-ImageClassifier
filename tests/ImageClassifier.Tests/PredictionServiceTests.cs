using ImageClassifier.Core;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Services;
using ImageClassifier.Core.Validation;
using SkiaSharp;

namespace ImageClassifier.Tests;

public sealed class PredictionServiceTests : IClassFixture<RealModelFixture>
{
    private readonly RealModelFixture _fixture;

    public PredictionServiceTests(RealModelFixture fixture) => _fixture = fixture;

    [Fact]
    public void Missing_model_has_a_clear_error()
    {
        var missing = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "classifier.zip");
        var exception = Assert.Throws<ModelLoadException>(() => new ImageClassifierService(missing));
        Assert.Contains("bulunamadı", exception.Message);
    }

    [Fact]
    public void Corrupted_model_has_a_clear_error()
    {
        using var temporary = new TemporaryFiles();
        var modelPath = Path.Combine(temporary.Root, "classifier.zip");
        File.WriteAllText(modelPath, "not a model");
        var exception = Assert.Throws<ModelLoadException>(() => new ImageClassifierService(modelPath));
        Assert.Contains("bozuk", exception.Message);
    }

    [Fact]
    public void Model_path_resolution_is_independent_of_current_directory()
    {
        using var temporary = new TemporaryFiles();
        var expected = Path.Combine(temporary.Root, "Models", "classifier.zip");
        Assert.Equal(expected, ModelPathResolver.Resolve(temporary.Root));
    }

    [Fact]
    public void Real_model_loads_and_returns_mapped_scores()
    {
        using var temporary = new TemporaryFiles();
        var imagePath = Path.Combine(temporary.Root, "sample.png");
        WriteImage(imagePath, new SKColor(42, 132, 78));

        var result = _fixture.Classifier.Predict(imagePath);

        Assert.Contains(result.PredictedCategory, ProjectInfo.PlannedCategories);
        Assert.NotNull(result.Confidence);
        Assert.InRange(result.Confidence!.Value, 0, 1);
        Assert.Equal(4, result.Scores.Count);
        Assert.Equal(ProjectInfo.PlannedCategories.Order(), result.Scores.Select(score => score.Label).Order());
        Assert.All(result.Scores, score => Assert.True(float.IsFinite(score.Score)));
        Assert.True(result.InferenceDuration > TimeSpan.Zero);
    }

    [Fact]
    public void Repeated_predictions_remain_usable()
    {
        using var temporary = new TemporaryFiles();
        var firstPath = Path.Combine(temporary.Root, "first.jpg");
        var secondPath = Path.Combine(temporary.Root, "second.png");
        WriteImage(firstPath, new SKColor(210, 210, 210), SKEncodedImageFormat.Jpeg);
        WriteImage(secondPath, new SKColor(25, 120, 190));

        var first = _fixture.Classifier.Predict(firstPath);
        var second = _fixture.Classifier.Predict(secondPath);

        Assert.Contains(first.PredictedCategory, ProjectInfo.PlannedCategories);
        Assert.Contains(second.PredictedCategory, ProjectInfo.PlannedCategories);
    }

    [Fact]
    public async Task Concurrent_predictions_remain_usable()
    {
        using var temporary = new TemporaryFiles();
        var imagePath = Path.Combine(temporary.Root, "concurrent.png");
        WriteImage(imagePath, new SKColor(80, 140, 200));

        var predictions = await Task.WhenAll(Enumerable.Range(0, 3)
            .Select(_ => Task.Run(() => _fixture.Classifier.Predict(imagePath))));

        Assert.All(predictions, result =>
            Assert.Contains(result.PredictedCategory, ProjectInfo.PlannedCategories));
    }

    [Fact]
    public void Disposed_classifier_rejects_prediction()
    {
        using var temporary = new TemporaryFiles();
        var imagePath = Path.Combine(temporary.Root, "sample.png");
        WriteImage(imagePath, new SKColor(20, 40, 60));
        var modelPath = Path.Combine(FindRepositoryRoot(), "models", "classifier.zip");
        var classifier = new ImageClassifierService(modelPath);
        classifier.Dispose();

        Assert.Throws<ObjectDisposedException>(() => classifier.Predict(imagePath));
    }

    [Fact]
    public void Image_deleted_before_prediction_is_rejected()
    {
        using var temporary = new TemporaryFiles();
        var path = Path.Combine(temporary.Root, "deleted.png");
        WriteImage(path, new SKColor(1, 2, 3));
        File.Delete(path);

        var exception = Assert.Throws<ArgumentException>(() => _fixture.Classifier.Predict(path));
        Assert.Contains("bulunamadı", exception.Message);
    }

    [Fact]
    public void Empty_image_is_rejected()
    {
        using var temporary = new TemporaryFiles();
        var path = Path.Combine(temporary.Root, "empty.png");
        File.WriteAllBytes(path, []);
        var result = new ImageFileValidator().Validate(path);
        Assert.False(result.IsValid);
        Assert.Contains("boş", result.Error);
    }

    private static void WriteImage(
        string path,
        SKColor color,
        SKEncodedImageFormat format = SKEncodedImageFormat.Png)
    {
        using var bitmap = new SKBitmap(32, 32);
        bitmap.Erase(color);
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(format, 95);
        using var stream = File.Create(path);
        data.SaveTo(stream);
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "YMH219-ImageClassifier.sln")))
                return directory.FullName;
            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Repository root bulunamadı.");
    }

    private sealed class TemporaryFiles : IDisposable
    {
        public TemporaryFiles()
        {
            Root = Path.Combine(Path.GetTempPath(), "ymh219-prediction-tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Root);
        }

        public string Root { get; }

        public void Dispose()
        {
            if (Directory.Exists(Root))
                Directory.Delete(Root, true);
        }
    }
}

public sealed class RealModelFixture : IDisposable
{
    public RealModelFixture()
    {
        var root = FindRepositoryRoot();
        Classifier = new ImageClassifierService(Path.Combine(root, "models", "classifier.zip"));
    }

    public ImageClassifierService Classifier { get; }

    public void Dispose() => Classifier.Dispose();

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "YMH219-ImageClassifier.sln")))
                return directory.FullName;
            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Repository root bulunamadı.");
    }
}
