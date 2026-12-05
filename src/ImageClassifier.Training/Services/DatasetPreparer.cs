using ImageClassifier.Core;
using ImageClassifier.Core.Validation;
using ImageClassifier.Training.Configuration;
using ImageClassifier.Training.Data;

namespace ImageClassifier.Training.Services;

public sealed class DatasetPreparer
{
    private static readonly ImageFileValidator ImageValidator = new();

    public DatasetPreparationResult Prepare(DatasetOptions options)
    {
        options.Validate();
        var sourceRoot = Path.GetFullPath(options.SourceDirectory);
        if (!Directory.Exists(sourceRoot))
            throw new DirectoryNotFoundException($"Dataset dizini bulunamadı: {sourceRoot}");

        var candidates = new List<CandidateImage>();
        var seenHashes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var unsupported = 0;
        var invalid = 0;
        var duplicates = 0;

        foreach (var label in ProjectInfo.PlannedCategories)
        {
            var categoryDirectory = Directory.EnumerateDirectories(sourceRoot, "*", SearchOption.TopDirectoryOnly)
                .FirstOrDefault(path => CategoryNormalizer.TryNormalize(Path.GetFileName(path), out var normalized)
                    && normalized == label)
                ?? throw new InvalidDataException($"Zorunlu kategori dizini bulunamadı: {label}");

            foreach (var path in Directory.EnumerateFiles(categoryDirectory, "*", SearchOption.AllDirectories)
                         .OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
            {
                if (!ImageValidator.IsSupportedExtension(path))
                {
                    unsupported++;
                    continue;
                }

                var validation = ImageValidator.Validate(path);
                if (!validation.IsValid)
                {
                    invalid++;
                    continue;
                }

                var hash = FileHashCalculator.CalculateSha256(path);
                if (!seenHashes.Add(hash))
                {
                    duplicates++;
                    continue;
                }

                candidates.Add(new(
                    path,
                    Path.GetRelativePath(sourceRoot, path).Replace('\\', '/'),
                    label,
                    hash));
            }
        }

        var selected = new List<CandidateImage>();
        foreach (var label in ProjectInfo.PlannedCategories)
        {
            var category = candidates
                .Where(candidate => candidate.Label == label)
                .OrderBy(candidate => FileHashCalculator.CalculateTextSha256(
                    $"{options.Seed}|{candidate.Label}|{candidate.RelativePath}"), StringComparer.Ordinal)
                .Take(options.MaxPerCategory)
                .ToList();

            if (category.Count < options.MaxPerCategory)
                throw new InvalidDataException(
                    $"{label} kategorisinde {options.MaxPerCategory} geçerli ve benzersiz görüntü gerekli; {category.Count} bulundu.");

            selected.AddRange(category);
        }

        var categoryOrder = ProjectInfo.PlannedCategories.ToArray();
        var entries = selected
            .GroupBy(candidate => candidate.Label)
            .SelectMany(group => SplitCategory(group.ToList(), options))
            .OrderBy(entry => Array.IndexOf(categoryOrder, entry.Label))
            .ThenBy(entry => entry.Split)
            .ThenBy(entry => entry.RelativePath, StringComparer.Ordinal)
            .ToList();

        var manifest = new DatasetManifest(
            DatasetManifest.TrashNetName,
            DatasetManifest.TrashNetUrl,
            DatasetManifest.TrashNetLicense,
            DateTimeOffset.UtcNow,
            options.Seed,
            options.MaxPerCategory,
            entries);

        DatasetManifestStore.Save(manifest, options.ManifestPath);
        return new(manifest, unsupported, invalid, duplicates);
    }

    private static IEnumerable<DatasetManifestEntry> SplitCategory(
        IReadOnlyList<CandidateImage> candidates,
        DatasetOptions options)
    {
        var trainCount = (int)Math.Floor(candidates.Count * options.TrainingFraction);
        var validationCount = (int)Math.Floor(candidates.Count * options.ValidationFraction);

        for (var index = 0; index < candidates.Count; index++)
        {
            var split = index < trainCount
                ? DatasetSplit.Train
                : index < trainCount + validationCount
                    ? DatasetSplit.Validation
                    : DatasetSplit.Test;
            var candidate = candidates[index];
            yield return new(candidate.RelativePath, candidate.Label, split, candidate.Sha256);
        }
    }
}
