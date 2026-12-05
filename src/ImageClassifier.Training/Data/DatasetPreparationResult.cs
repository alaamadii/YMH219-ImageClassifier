namespace ImageClassifier.Training.Data;

public sealed record DatasetPreparationResult(
    DatasetManifest Manifest,
    int UnsupportedFiles,
    int InvalidImages,
    int DuplicateImages);
