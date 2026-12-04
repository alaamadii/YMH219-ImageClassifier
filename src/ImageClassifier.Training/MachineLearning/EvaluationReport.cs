namespace ImageClassifier.Training.MachineLearning;

public sealed record ClassMetrics(
    string Label,
    int Support,
    int TruePositive,
    int FalsePositive,
    int FalseNegative,
    double Precision,
    double Recall,
    double F1Score);

public sealed record ConfusionEntry(string Actual, string Predicted, int Count);

public sealed record EvaluationReport(
    DateTimeOffset EvaluatedAtUtc,
    string Split,
    int SampleCount,
    double MicroAccuracy,
    double MacroAccuracy,
    double LogLoss,
    double LogLossReduction,
    IReadOnlyList<ClassMetrics> PerClass,
    IReadOnlyList<ConfusionEntry> ConfusionMatrix);

public sealed record ModelInfo(
    string ModelVersion,
    DateTimeOffset CreatedAtUtc,
    string ModelFile,
    string Sha256,
    long SizeBytes,
    string Framework,
    string MlNetVersion,
    string MlNetVisionVersion,
    string TensorFlowRuntimeVersion,
    string Architecture,
    int Epochs,
    int BatchSize,
    float LearningRate,
    int Seed,
    string Dataset,
    string DatasetSource,
    string DatasetLicense,
    IReadOnlyList<string> Categories,
    IReadOnlyDictionary<string, int> TrainingCounts,
    IReadOnlyDictionary<string, int> ValidationCounts,
    IReadOnlyDictionary<string, int> TestCounts,
    int TrainingSamples,
    int ValidationSamples,
    int TestSamples,
    double TrainingDurationSeconds,
    double EvaluationDurationSeconds,
    double ApproximateInferenceMilliseconds,
    EvaluationReport TestEvaluation);
