namespace ImageClassifier.Training.Data;

public sealed record DatasetManifest(
    string DatasetName,
    string SourceUrl,
    string License,
    DateTimeOffset CreatedAtUtc,
    int Seed,
    int MaxPerCategory,
    IReadOnlyList<DatasetManifestEntry> Entries)
{
    public const string TrashNetName = "TrashNet (resized)";
    public const string TrashNetUrl = "https://huggingface.co/datasets/garythung/trashnet";
    public const string TrashNetLicense = "MIT";
}
