using ImageClassifier.Core;

namespace ImageClassifier.Training.Services;

public static class CategoryNormalizer
{
    private static readonly IReadOnlyDictionary<string, string> Categories =
        ProjectInfo.PlannedCategories.ToDictionary(category => category, StringComparer.OrdinalIgnoreCase);

    public static bool TryNormalize(string? value, out string category)
    {
        if (value is not null && Categories.TryGetValue(value.Trim(), out var normalized))
        {
            category = normalized;
            return true;
        }

        category = string.Empty;
        return false;
    }
}
