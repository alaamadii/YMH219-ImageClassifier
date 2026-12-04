using Microsoft.ML.Data;

namespace ImageClassifier.Training.MachineLearning;

public sealed class ModelInput
{
    public string Label { get; init; } = string.Empty;

    [VectorType]
    public byte[] Image { get; init; } = [];
}

internal sealed class PredictionRow
{
    public string Label { get; init; } = string.Empty;
    public string PredictedLabelValue { get; init; } = string.Empty;
    public float[] Score { get; init; } = [];
}

public sealed class ModelPrediction
{
    public string PredictedLabelValue { get; init; } = string.Empty;
    public float[] Score { get; init; } = [];
}
