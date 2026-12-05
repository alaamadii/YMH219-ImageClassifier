using ImageClassifier.Training.Configuration;
using ImageClassifier.Training.Data;
using ImageClassifier.Training.MachineLearning;
using ImageClassifier.Training.Services;
using ImageClassifier.Core.Validation;
using Microsoft.ML;
using SkiaSharp;

namespace ImageClassifier.Tests;

public sealed class DatasetPipelineTests
{
    [Theory]
    [InlineData("sample.jpg")]
    [InlineData("sample.JPEG")]
    [InlineData("sample.png")]
    public void Supported_image_extensions_are_accepted(string path) =>
        Assert.True(new ImageFileValidator().IsSupportedExtension(path));

    [Theory]
    [InlineData("sample.gif")]
    [InlineData("sample.txt")]
    [InlineData("sample")]
    public void Unsupported_image_extensions_are_rejected(string path) =>
        Assert.False(new ImageFileValidator().IsSupportedExtension(path));

    [Fact]
    public void Missing_and_corrupted_images_are_rejected()
    {
        using var fixture = new TemporaryDataset();
        var validator = new ImageFileValidator();
        Assert.False(validator.Validate(Path.Combine(fixture.Root, "missing.jpg")).IsValid);
        var corrupt = Path.Combine(fixture.Root, "corrupt.jpg");
        File.WriteAllText(corrupt, "not an image");
        Assert.False(validator.Validate(corrupt).IsValid);
    }

    [Theory]
    [InlineData("plastic", "Plastic")]
    [InlineData("PAPER", "Paper")]
    [InlineData(" Glass ", "Glass")]
    [InlineData("metal", "Metal")]
    public void Categories_are_normalized(string value, string expected)
    {
        Assert.True(CategoryNormalizer.TryNormalize(value, out var category));
        Assert.Equal(expected, category);
    }

    [Fact]
    public void Unknown_category_is_rejected() =>
        Assert.False(CategoryNormalizer.TryNormalize("cardboard", out _));

    [Fact]
    public void Preparation_is_deterministic_stratified_and_leakage_free()
    {
        using var fixture = TemporaryDataset.CreatePopulated(12);
        var firstPath = Path.Combine(fixture.Root, "first.json");
        var secondPath = Path.Combine(fixture.Root, "second.json");
        var preparer = new DatasetPreparer();
        var first = preparer.Prepare(new(fixture.DatasetRoot, firstPath, MaxPerCategory: 10));
        var second = preparer.Prepare(new(fixture.DatasetRoot, secondPath, MaxPerCategory: 10));

        Assert.Equal(
            first.Manifest.Entries.Select(entry => (entry.RelativePath, entry.Label, entry.Split, entry.Sha256)),
            second.Manifest.Entries.Select(entry => (entry.RelativePath, entry.Label, entry.Split, entry.Sha256)));
        Assert.Equal(40, first.Manifest.Entries.Count);
        Assert.Equal(40, first.Manifest.Entries.Select(entry => entry.Sha256).Distinct().Count());
        Assert.All(first.Manifest.Entries, entry => Assert.False(Path.IsPathRooted(entry.RelativePath)));
        foreach (var label in new[] { "Plastic", "Paper", "Glass", "Metal" })
        {
            Assert.Equal(7, first.Manifest.Entries.Count(entry => entry.Label == label && entry.Split == DatasetSplit.Train));
            Assert.Equal(1, first.Manifest.Entries.Count(entry => entry.Label == label && entry.Split == DatasetSplit.Validation));
            Assert.Equal(2, first.Manifest.Entries.Count(entry => entry.Label == label && entry.Split == DatasetSplit.Test));
        }

        var loaded = DatasetManifestStore.Load(firstPath);
        Assert.Equal(first.Manifest.Entries.Count, loaded.Entries.Count);
    }

    [Fact]
    public void Exact_duplicates_are_removed_before_splitting()
    {
        using var fixture = TemporaryDataset.CreatePopulated(10);
        File.Copy(
            Path.Combine(fixture.DatasetRoot, "plastic", "image-000.png"),
            Path.Combine(fixture.DatasetRoot, "plastic", "duplicate.png"));

        var result = new DatasetPreparer().Prepare(new(
            fixture.DatasetRoot, Path.Combine(fixture.Root, "manifest.json"), MaxPerCategory: 10));

        Assert.Equal(1, result.DuplicateImages);
        Assert.Equal(40, result.Manifest.Entries.Select(entry => entry.Sha256).Distinct().Count());
    }

    [Fact]
    public void Missing_or_empty_dataset_has_a_clear_error()
    {
        using var fixture = new TemporaryDataset();
        Assert.Throws<DirectoryNotFoundException>(() => new DatasetPreparer().Prepare(new(
            Path.Combine(fixture.Root, "missing"), Path.Combine(fixture.Root, "manifest.json"))));
        Assert.Throws<InvalidDataException>(() => new DatasetPreparer().Prepare(new(
            fixture.Root, Path.Combine(fixture.Root, "manifest.json"))));
    }

    [Fact]
    public void Saved_model_can_be_loaded_for_prediction()
    {
        using var fixture = new TemporaryDataset();
        var imagePath = Path.Combine(fixture.Root, "image.png");
        TemporaryDataset.WriteImage(imagePath, 42);
        var context = new MLContext(219);
        var data = context.Data.LoadFromEnumerable(new[]
        {
            new ModelInput { Label = "Plastic", Image = File.ReadAllBytes(imagePath) }
        });
        var model = context.Transforms.CopyColumns(
            nameof(ModelPrediction.PredictedLabelValue), nameof(ModelInput.Label)).Fit(data);
        var modelPath = Path.Combine(fixture.Root, "model.zip");
        context.Model.Save(model, data.Schema, modelPath);

        var prediction = ModelArtifactLoader.Predict(modelPath, imagePath);
        Assert.NotNull(prediction);
    }

    private sealed class TemporaryDataset : IDisposable
    {
        public TemporaryDataset()
        {
            Root = Path.Combine(Path.GetTempPath(), "ymh219-tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Root);
        }

        public string Root { get; }
        public string DatasetRoot => Path.Combine(Root, "dataset");

        public static TemporaryDataset CreatePopulated(int countPerCategory)
        {
            var fixture = new TemporaryDataset();
            var id = 1;
            foreach (var category in new[] { "plastic", "paper", "glass", "metal" })
            {
                var directory = Path.Combine(fixture.DatasetRoot, category);
                Directory.CreateDirectory(directory);
                for (var index = 0; index < countPerCategory; index++)
                    WriteImage(Path.Combine(directory, $"image-{index:000}.png"), id++);
            }
            return fixture;
        }

        public static void WriteImage(string path, int value)
        {
            using var bitmap = new SKBitmap(4, 4);
            bitmap.Erase(new SKColor((byte)value, (byte)(value * 3), (byte)(value * 7)));
            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            using var stream = File.Create(path);
            data.SaveTo(stream);
        }

        public void Dispose()
        {
            if (Directory.Exists(Root))
                Directory.Delete(Root, true);
        }
    }
}
