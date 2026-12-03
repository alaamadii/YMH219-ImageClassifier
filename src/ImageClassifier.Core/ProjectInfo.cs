namespace ImageClassifier.Core;

/// <summary>
/// Phase 1 project metadata. Machine-learning contracts and services will be
/// introduced only after the dataset and training pipeline have been approved.
/// </summary>
public static class ProjectInfo
{
    public const string Name = "YMH219 Image Classifier";

    public static IReadOnlyList<string> PlannedCategories { get; } =
        ["Plastic", "Paper", "Glass", "Metal"];
}
