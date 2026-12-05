using ImageClassifier.Core.Models;
using ImageClassifier.Core.Services;
using ImageClassifier.Core.Validation;

namespace ImageClassifier.App;

public sealed class ClassificationController
{
    private readonly IImageClassifier? _classifier;
    private readonly IImageFileValidator _validator;

    public ClassificationController(
        IImageClassifier? classifier,
        IImageFileValidator validator,
        string? modelError = null)
    {
        _classifier = classifier;
        _validator = validator;
        ModelError = modelError;
    }

    public string? SelectedImagePath { get; private set; }
    public string? ModelError { get; }
    public bool IsModelAvailable => _classifier is not null;
    public bool CanPredict => IsModelAvailable && SelectedImagePath is not null;

    public ImageValidationResult SelectImage(string path)
    {
        var result = _validator.Validate(path);
        SelectedImagePath = result.IsValid ? Path.GetFullPath(path) : null;
        return result;
    }

    public async Task<PredictionResult> PredictAsync(CancellationToken cancellationToken = default)
    {
        if (_classifier is null)
            throw new InvalidOperationException(ModelError ?? "Model kullanılamıyor.");
        if (SelectedImagePath is null)
            throw new InvalidOperationException("Önce geçerli bir görüntü seçin.");

        var validation = _validator.Validate(SelectedImagePath);
        if (!validation.IsValid)
        {
            SelectedImagePath = null;
            throw new InvalidOperationException(validation.Error);
        }

        return await Task.Run(() => _classifier.Predict(SelectedImagePath), cancellationToken);
    }

    public void ClearSelection() => SelectedImagePath = null;
}
