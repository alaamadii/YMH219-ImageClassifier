namespace ImageClassifier.Training.Data;

internal sealed record CandidateImage(
    string FullPath,
    string RelativePath,
    string Label,
    string Sha256);
