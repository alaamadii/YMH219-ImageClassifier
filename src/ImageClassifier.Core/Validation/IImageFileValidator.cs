namespace ImageClassifier.Core.Validation;

public interface IImageFileValidator
{
    bool IsSupportedExtension(string path);
    ImageValidationResult Validate(string path);
}
