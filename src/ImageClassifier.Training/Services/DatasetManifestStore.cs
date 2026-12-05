using System.Text.Json;
using System.Text.Json.Serialization;
using ImageClassifier.Training.Data;

namespace ImageClassifier.Training.Services;

public static class DatasetManifestStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public static void Save(DatasetManifest manifest, string path)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (directory is not null)
            Directory.CreateDirectory(directory);

        File.WriteAllText(path, JsonSerializer.Serialize(manifest, Options) + Environment.NewLine);
    }

    public static DatasetManifest Load(string path) =>
        JsonSerializer.Deserialize<DatasetManifest>(File.ReadAllText(path), Options)
        ?? throw new InvalidDataException($"Manifest okunamadı: {path}");
}
