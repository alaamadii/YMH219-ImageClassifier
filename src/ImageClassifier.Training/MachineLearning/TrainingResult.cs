namespace ImageClassifier.Training.MachineLearning;

public sealed record TrainingResult(string ModelPath, EvaluationReport Evaluation, ModelInfo ModelInfo);
