using System.Text.Json;
using ImageClassifier.Core;
using ImageClassifier.Training.Data;
using ImageClassifier.Training.Services;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Training.MachineLearning;

public sealed class ModelEvaluator
{
    public EvaluationReport Evaluate(string modelPath, string datasetRoot, string manifestPath, string outputPath, int seed)
    {
        var manifest = DatasetManifestStore.Load(manifestPath);
        DatasetLoader.ValidateManifest(manifest);
        var rows = DatasetLoader.LoadRows(manifest, DatasetSplit.Test, datasetRoot);
        var context = new MLContext(seed);
        var data = context.Data.LoadFromEnumerable(rows);
        var model = context.Model.Load(modelPath, out _);
        var predictions = model.Transform(data);
        var metrics = context.MulticlassClassification.Evaluate(predictions, "LabelAsKey", "Score", "PredictedLabel");
        var report = Build(metrics, context.Data.CreateEnumerable<PredictionRow>(predictions, false));
        Save(report, outputPath);
        return report;
    }

    internal static EvaluationReport Build(MulticlassClassificationMetrics metrics, IEnumerable<PredictionRow> predictionRows)
    {
        var rows = predictionRows.ToList();
        var confusion = ProjectInfo.PlannedCategories
            .SelectMany(actual => ProjectInfo.PlannedCategories.Select(predicted => new ConfusionEntry(
                actual, predicted, rows.Count(row => row.Label == actual && row.PredictedLabelValue == predicted))))
            .ToList();
        var perClass = ProjectInfo.PlannedCategories.Select(label =>
        {
            var tp = confusion.Single(entry => entry.Actual == label && entry.Predicted == label).Count;
            var fp = confusion.Where(entry => entry.Actual != label && entry.Predicted == label).Sum(entry => entry.Count);
            var fn = confusion.Where(entry => entry.Actual == label && entry.Predicted != label).Sum(entry => entry.Count);
            var precision = Divide(tp, tp + fp);
            var recall = Divide(tp, tp + fn);
            var f1 = precision + recall == 0 ? 0 : 2 * precision * recall / (precision + recall);
            return new ClassMetrics(label, rows.Count(row => row.Label == label), tp, fp, fn, precision, recall, f1);
        }).ToList();
        return new(DateTimeOffset.UtcNow, "test", rows.Count, metrics.MicroAccuracy, metrics.MacroAccuracy,
            metrics.LogLoss, metrics.LogLossReduction, perClass, confusion);
    }

    public static void Save(EvaluationReport report, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path, JsonSerializer.Serialize(report, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        }) + Environment.NewLine);
    }

    private static double Divide(int numerator, int denominator) => denominator == 0 ? 0 : (double)numerator / denominator;
}
