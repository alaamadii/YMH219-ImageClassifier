using ImageClassifier.Core;
using ImageClassifier.Core.Validation;
using ImageClassifier.Training.Data;
using ImageClassifier.Training.Services;

namespace ImageClassifier.Training.MachineLearning;

public static class DatasetLoader
{
    private static readonly ImageFileValidator ImageValidator = new();

    public static List<ModelInput> LoadRows(DatasetManifest manifest, DatasetSplit split, string datasetRoot)
    {
        var categoryOrder = ProjectInfo.PlannedCategories.ToArray();
        var root = Path.GetFullPath(datasetRoot) + Path.DirectorySeparatorChar;
        return manifest.Entries
            .Where(entry => entry.Split == split)
            .OrderBy(entry => Array.IndexOf(categoryOrder, entry.Label))
            .ThenBy(entry => entry.RelativePath, StringComparer.Ordinal)
            .Select(entry =>
            {
                var path = Path.GetFullPath(Path.Combine(datasetRoot, entry.RelativePath));
                if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"Manifest yolu dataset dışına çıkıyor: {entry.RelativePath}");
                if (!ImageValidator.Validate(path).IsValid)
                    throw new InvalidDataException($"Manifest görüntüsü okunamadı: {entry.RelativePath}");
                if (!FileHashCalculator.CalculateSha256(path).Equals(entry.Sha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"Manifest hash uyuşmazlığı: {entry.RelativePath}");
                return new ModelInput { Label = entry.Label, Image = File.ReadAllBytes(path) };
            })
            .ToList();
    }

    public static void ValidateManifest(DatasetManifest manifest)
    {
        if (manifest.Entries.Count == 0)
            throw new InvalidDataException("Manifest boş.");
        if (manifest.Entries.GroupBy(entry => entry.Sha256).Any(group => group.Count() > 1))
            throw new InvalidDataException("Manifest farklı split'ler arasında yinelenen içerik hash'i içeriyor.");

        foreach (var category in ProjectInfo.PlannedCategories)
        foreach (var split in Enum.GetValues<DatasetSplit>())
            if (!manifest.Entries.Any(entry => entry.Label == category && entry.Split == split))
                throw new InvalidDataException($"Manifest eksik: {category}/{split}");
    }
}
