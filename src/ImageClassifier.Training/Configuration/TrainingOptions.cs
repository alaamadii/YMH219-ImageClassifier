using Microsoft.ML.Vision;

namespace ImageClassifier.Training.Configuration;

public sealed record TrainingOptions(
    string DatasetRoot,
    string ManifestPath,
    string ModelPath,
    string WorkspacePath,
    string EvaluationPath,
    string ModelInfoPath,
    int Seed = 219,
    int Epochs = 10,
    int BatchSize = 10,
    float LearningRate = 0.01f,
    ImageClassificationTrainer.Architecture Architecture = ImageClassificationTrainer.Architecture.MobilenetV2)
{
    public void Validate()
    {
        if (Epochs <= 0) throw new ArgumentOutOfRangeException(nameof(Epochs));
        if (BatchSize <= 0) throw new ArgumentOutOfRangeException(nameof(BatchSize));
        if (LearningRate <= 0) throw new ArgumentOutOfRangeException(nameof(LearningRate));
        if (!Directory.Exists(DatasetRoot))
            throw new DirectoryNotFoundException($"Dataset root was not found: {DatasetRoot}");
        if (!File.Exists(ManifestPath))
            throw new FileNotFoundException("Dataset manifest was not found.", ManifestPath);
    }
}
