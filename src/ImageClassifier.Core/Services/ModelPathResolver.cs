namespace ImageClassifier.Core.Services;

public static class ModelPathResolver
{
    public const string ModelsDirectory = "Models";
    public const string ModelFileName = "classifier.zip";

    public static string Resolve(string? applicationBaseDirectory = null)
    {
        var baseDirectory = Path.GetFullPath(applicationBaseDirectory ?? AppContext.BaseDirectory);
        return Path.Combine(baseDirectory, ModelsDirectory, ModelFileName);
    }
}
