using ImageClassifier.App;
using ImageClassifier.Core.Models;
using ImageClassifier.Core.Services;
using ImageClassifier.Core.Validation;

namespace ImageClassifier.Tests;

public sealed class ClassificationControllerTests
{
    [Fact]
    public async Task Selection_prediction_and_clear_update_controller_state()
    {
        var classifier = new RecordingClassifier();
        var controller = new ClassificationController(classifier, new ConfigurableValidator(isValid: true));
        var relativePath = "selected.png";

        var validation = controller.SelectImage(relativePath);
        var result = await controller.PredictAsync();

        Assert.True(validation.IsValid);
        Assert.True(controller.CanPredict);
        Assert.Equal(Path.GetFullPath(relativePath), classifier.LastImagePath);
        Assert.Equal("Glass", result.PredictedCategory);

        controller.ClearSelection();
        Assert.Null(controller.SelectedImagePath);
        Assert.False(controller.CanPredict);
    }

    [Fact]
    public void Invalid_selection_clears_previous_valid_selection()
    {
        var validator = new ConfigurableValidator(isValid: true);
        var controller = new ClassificationController(new RecordingClassifier(), validator);
        controller.SelectImage("valid.png");
        validator.IsValid = false;

        var result = controller.SelectImage("invalid.png");

        Assert.False(result.IsValid);
        Assert.Null(controller.SelectedImagePath);
        Assert.False(controller.CanPredict);
    }

    [Fact]
    public async Task Unavailable_model_has_clear_state_and_error()
    {
        var controller = new ClassificationController(
            classifier: null,
            new ConfigurableValidator(isValid: true),
            "Model test amacıyla kullanılamıyor.");
        controller.SelectImage("selected.png");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => controller.PredictAsync());

        Assert.False(controller.IsModelAvailable);
        Assert.False(controller.CanPredict);
        Assert.Contains("kullanılamıyor", exception.Message);
    }

    [Fact]
    public async Task Image_invalidated_after_selection_is_rejected_and_cleared()
    {
        var validator = new ConfigurableValidator(isValid: true);
        var classifier = new RecordingClassifier();
        var controller = new ClassificationController(classifier, validator);
        controller.SelectImage("deleted.png");
        validator.IsValid = false;

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => controller.PredictAsync());

        Assert.Contains("bulunamadı", exception.Message);
        Assert.Null(controller.SelectedImagePath);
        Assert.Equal(0, classifier.CallCount);
    }

    [Fact]
    public async Task Precancelled_prediction_does_not_call_classifier()
    {
        var classifier = new RecordingClassifier();
        var controller = new ClassificationController(classifier, new ConfigurableValidator(isValid: true));
        controller.SelectImage("selected.png");
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => controller.PredictAsync(cancellation.Token));

        Assert.Equal(0, classifier.CallCount);
    }

    [Fact]
    public void Null_validator_is_rejected_immediately() =>
        Assert.Throws<ArgumentNullException>(() =>
            new ClassificationController(new RecordingClassifier(), null!));

    private sealed class RecordingClassifier : IImageClassifier
    {
        public int CallCount { get; private set; }
        public string? LastImagePath { get; private set; }

        public PredictionResult Predict(string imagePath)
        {
            CallCount++;
            LastImagePath = imagePath;
            return new PredictionResult(
                "Glass",
                0.8f,
                [new ClassScore("Glass", 0.8f)],
                TimeSpan.FromMilliseconds(5));
        }
    }

    private sealed class ConfigurableValidator(bool isValid) : IImageFileValidator
    {
        public bool IsValid { get; set; } = isValid;

        public bool IsSupportedExtension(string path) => IsValid;

        public ImageValidationResult Validate(string path) => IsValid
            ? new ImageValidationResult(true)
            : new ImageValidationResult(false, "Görüntü dosyası bulunamadı.");
    }
}
