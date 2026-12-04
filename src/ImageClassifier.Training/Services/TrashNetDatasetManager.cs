using System.IO.Compression;

namespace ImageClassifier.Training.Services;

public static class TrashNetDatasetManager
{
    public const string ArchiveUrl =
        "https://huggingface.co/datasets/garythung/trashnet/resolve/main/dataset-resized.zip?download=true";

    public static async Task DownloadAsync(string archivePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.GetFullPath(archivePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        var temporaryPath = fullPath + ".download";

        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
        using var response = await client.GetAsync(ArchiveUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        await using (var source = await response.Content.ReadAsStreamAsync(cancellationToken))
        await using (var destination = File.Create(temporaryPath))
            await source.CopyToAsync(destination, cancellationToken);

        File.Move(temporaryPath, fullPath, true);
    }

    public static string Extract(string archivePath, string destinationDirectory)
    {
        var destinationRoot = Path.GetFullPath(destinationDirectory);
        Directory.CreateDirectory(destinationRoot);

        using var archive = ZipFile.OpenRead(archivePath);
        foreach (var entry in archive.Entries)
        {
            var destinationPath = Path.GetFullPath(Path.Combine(destinationRoot, entry.FullName));
            if (!destinationPath.StartsWith(destinationRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Güvenli olmayan ZIP girdisi: {entry.FullName}");

            if (string.IsNullOrEmpty(entry.Name))
            {
                Directory.CreateDirectory(destinationPath);
                continue;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
            entry.ExtractToFile(destinationPath, true);
        }

        var datasetRoot = Path.Combine(destinationRoot, "dataset-resized");
        if (!Directory.Exists(datasetRoot))
            throw new InvalidDataException("Arşivde dataset-resized dizini bulunamadı.");
        return datasetRoot;
    }
}
