namespace ImageClassifier.Core.Models;

public sealed record PredictionResult(
    string PredictedCategory,
    float? Confidence,
    IReadOnlyList<ClassScore> Scores,
    TimeSpan InferenceDuration);
