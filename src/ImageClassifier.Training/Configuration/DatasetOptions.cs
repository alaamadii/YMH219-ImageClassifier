namespace ImageClassifier.Training.Configuration;

public sealed record DatasetOptions(
    string SourceDirectory,
    string ManifestPath,
    int Seed = 219,
    int MaxPerCategory = 100,
    double TrainingFraction = 0.70,
    double ValidationFraction = 0.15)
{
    public double TestFraction => 1 - TrainingFraction - ValidationFraction;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(SourceDirectory))
            throw new ArgumentException("Dataset source directory is required.", nameof(SourceDirectory));
        if (string.IsNullOrWhiteSpace(ManifestPath))
            throw new ArgumentException("Manifest output path is required.", nameof(ManifestPath));
        if (MaxPerCategory < 3)
            throw new ArgumentOutOfRangeException(nameof(MaxPerCategory), "At least three images per category are required.");
        if (TrainingFraction is <= 0 or >= 1)
            throw new ArgumentOutOfRangeException(nameof(TrainingFraction));
        if (ValidationFraction is <= 0 or >= 1)
            throw new ArgumentOutOfRangeException(nameof(ValidationFraction));
        if (TestFraction <= 0)
            throw new ArgumentException("Training and validation fractions must leave a positive test fraction.");
    }
}
