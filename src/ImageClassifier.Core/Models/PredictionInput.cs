using Microsoft.ML.Data;

namespace ImageClassifier.Core.Models;

public sealed class PredictionInput
{
    public string Label { get; init; } = string.Empty;

    [VectorType]
    public byte[] Image { get; init; } = [];
}
