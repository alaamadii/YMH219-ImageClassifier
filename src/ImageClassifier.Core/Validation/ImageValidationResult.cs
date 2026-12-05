namespace ImageClassifier.Core.Validation;

public sealed record ImageValidationResult(bool IsValid, string? Error = null);
