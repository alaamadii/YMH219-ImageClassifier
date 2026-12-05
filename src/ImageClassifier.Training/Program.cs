using ImageClassifier.Training.Configuration;
using ImageClassifier.Training.Data;
using ImageClassifier.Training.MachineLearning;
using ImageClassifier.Training.Services;
using static Tensorflow.Binding;

return await RunAsync(args);

static async Task<int> RunAsync(string[] args)
{
    try
    {
        if (args.Length == 0 || args[0] is "help" or "--help" or "-h")
        {
            PrintHelp();
            return 0;
        }

        var options = CliOptions.Parse(args.Skip(1).ToArray());
        switch (args[0].ToLowerInvariant())
        {
            case "download":
            {
                var archive = options.Get("archive", ".downloads/trashnet-dataset-resized.zip");
                var destination = options.Get("destination", "dataset/raw/trashnet");
                Console.WriteLine($"TrashNet indiriliyor: {TrashNetDatasetManager.ArchiveUrl}");
                await TrashNetDatasetManager.DownloadAsync(archive);
                var datasetRoot = TrashNetDatasetManager.Extract(archive, destination);
                Console.WriteLine($"Dataset hazır: {Path.GetFullPath(datasetRoot)}");
                break;
            }
            case "extract":
            {
                var root = TrashNetDatasetManager.Extract(
                    options.Get("archive", ".downloads/trashnet-dataset-resized.zip"),
                    options.Get("destination", "dataset/raw/trashnet"));
                Console.WriteLine($"Dataset hazır: {Path.GetFullPath(root)}");
                break;
            }
            case "prepare":
            {
                var result = new DatasetPreparer().Prepare(new DatasetOptions(
                    options.Require("dataset"), options.Get("manifest", "dataset/manifest.json"),
                    options.GetInt("seed", 219), options.GetInt("max-per-category", 100),
                    options.GetDouble("train-fraction", 0.70), options.GetDouble("validation-fraction", 0.15)));
                PrintManifestSummary(result);
                break;
            }
            case "runtime-smoke":
            {
                tf.enable_eager_execution();
                using var tensor = tf.constant(1);
                Console.WriteLine($"TensorFlow native runtime yüklendi. Version={tf.VERSION}; Tensor={tensor.numpy()}");
                break;
            }
            case "train":
            {
                Console.WriteLine("ML.NET ImageClassificationTrainer CPU eğitimi başlıyor...");
                var result = new ModelTrainer().Train(CreateTrainingOptions(options));
                Console.WriteLine($"Model: {Path.GetFullPath(result.ModelPath)}");
                PrintEvaluation(result.Evaluation);
                break;
            }
            case "evaluate":
            {
                var report = new ModelEvaluator().Evaluate(
                    options.Require("model"), options.Require("dataset"),
                    options.Get("manifest", "dataset/manifest.json"),
                    options.Get("output", "training-artifacts/evaluation.json"),
                    options.GetInt("seed", 219));
                PrintEvaluation(report);
                break;
            }
            case "smoke":
            {
                var prediction = ModelArtifactLoader.Predict(options.Require("model"), options.Require("image"));
                Console.WriteLine($"Model başarıyla yüklendi. Tahmin={prediction.PredictedLabelValue}");
                break;
            }
            default:
                throw new ArgumentException($"Bilinmeyen komut: {args[0]}");
        }

        return 0;
    }
    catch (Exception exception)
    {
        Console.Error.WriteLine($"HATA: {exception.Message}");
        return 1;
    }
}

static TrainingOptions CreateTrainingOptions(CliOptions options) => new(
    options.Require("dataset"), options.Get("manifest", "dataset/manifest.json"),
    options.Get("model", "models/classifier.zip"), options.Get("workspace", "training-artifacts/workspace"),
    options.Get("evaluation", "training-artifacts/evaluation.json"),
    options.Get("model-info", "models/model-info.json"), options.GetInt("seed", 219),
    options.GetInt("epochs", 10), options.GetInt("batch-size", 10), options.GetFloat("learning-rate", 0.01f));

static void PrintManifestSummary(DatasetPreparationResult result)
{
    Console.WriteLine($"Manifest hazır: {result.Manifest.Entries.Count} görüntü");
    foreach (var group in result.Manifest.Entries.GroupBy(entry => new { entry.Label, entry.Split }))
        Console.WriteLine($"  {group.Key.Label,-8} {group.Key.Split,-10} {group.Count(),3}");
    Console.WriteLine($"Atlanan: unsupported={result.UnsupportedFiles}, invalid={result.InvalidImages}, duplicate={result.DuplicateImages}");
}

static void PrintEvaluation(EvaluationReport report)
{
    Console.WriteLine($"Test: n={report.SampleCount}, MicroAccuracy={report.MicroAccuracy:F4}, " +
                      $"MacroAccuracy={report.MacroAccuracy:F4}, LogLoss={report.LogLoss:F4}");
    foreach (var item in report.PerClass)
        Console.WriteLine($"  {item.Label,-8} precision={item.Precision:F4} recall={item.Recall:F4} f1={item.F1Score:F4} n={item.Support}");
}

static void PrintHelp() => Console.WriteLine("""
YMH219 Image Classifier - eğitim araçları

Komutlar:
  download [--archive PATH] [--destination PATH]
  extract  [--archive PATH] [--destination PATH]
  prepare  --dataset PATH [--manifest PATH] [--seed 219] [--max-per-category 100]
  runtime-smoke
  train    --dataset PATH [--manifest PATH] [--model PATH] [--workspace PATH]
           [--seed 219] [--epochs 10] [--batch-size 10] [--learning-rate 0.01]
  evaluate --model PATH --dataset PATH [--manifest PATH] [--output PATH]
  smoke    --model PATH --image PATH
""");

internal sealed class CliOptions
{
    private readonly Dictionary<string, string> _values;
    private CliOptions(Dictionary<string, string> values) => _values = values;

    public static CliOptions Parse(string[] args)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var index = 0; index < args.Length; index += 2)
        {
            if (!args[index].StartsWith("--", StringComparison.Ordinal) || index + 1 >= args.Length)
                throw new ArgumentException("Seçenekler --ad değer biçiminde verilmelidir.");
            values[args[index][2..]] = args[index + 1];
        }
        return new(values);
    }

    public string Require(string name) => _values.TryGetValue(name, out var value)
        ? value : throw new ArgumentException($"Zorunlu seçenek eksik: --{name}");
    public string Get(string name, string fallback) => _values.GetValueOrDefault(name, fallback);
    public int GetInt(string name, int fallback) => _values.TryGetValue(name, out var value) ? int.Parse(value) : fallback;
    public float GetFloat(string name, float fallback) => _values.TryGetValue(name, out var value) ? float.Parse(value, System.Globalization.CultureInfo.InvariantCulture) : fallback;
    public double GetDouble(string name, double fallback) => _values.TryGetValue(name, out var value) ? double.Parse(value, System.Globalization.CultureInfo.InvariantCulture) : fallback;
}
