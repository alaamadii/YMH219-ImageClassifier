namespace ImageClassifier.Training.Data;

public sealed record DatasetManifestEntry(
    string RelativePath,
    string Label,
    DatasetSplit Split,
    string Sha256);
