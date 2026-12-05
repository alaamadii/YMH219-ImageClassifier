namespace ImageClassifier.Core.Models;

public sealed class PredictionOutput
{
    public string PredictedLabelValue { get; init; } = string.Empty;
    public float[] Score { get; init; } = [];
}
