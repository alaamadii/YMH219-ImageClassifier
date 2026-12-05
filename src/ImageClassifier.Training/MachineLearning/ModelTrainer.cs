using System.Text.Json;
using System.Diagnostics;
using ImageClassifier.Core;
using ImageClassifier.Training.Configuration;
using ImageClassifier.Training.Data;
using ImageClassifier.Training.Services;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace ImageClassifier.Training.MachineLearning;

public sealed class ModelTrainer
{
    private const string KeyLabel = "LabelAsKey";

    public TrainingResult Train(TrainingOptions options)
    {
        options.Validate();
        var manifest = DatasetManifestStore.Load(options.ManifestPath);
        DatasetLoader.ValidateManifest(manifest);

        var trainingRows = DatasetLoader.LoadRows(manifest, DatasetSplit.Train, options.DatasetRoot);
        var validationRows = DatasetLoader.LoadRows(manifest, DatasetSplit.Validation, options.DatasetRoot);
        var testRows = DatasetLoader.LoadRows(manifest, DatasetSplit.Test, options.DatasetRoot);

        var mlContext = new MLContext(options.Seed);
        mlContext.Log += (_, message) =>
        {
            if (!string.Equals(message.Kind.ToString(), "Trace", StringComparison.Ordinal))
                Console.WriteLine($"[{message.Kind}] {message.Message}");
        };
        var trainingData = mlContext.Data.LoadFromEnumerable(trainingRows);
        var validationData = mlContext.Data.LoadFromEnumerable(validationRows);
        var testData = mlContext.Data.LoadFromEnumerable(testRows);

        var labelEstimator = mlContext.Transforms.Conversion.MapValueToKey(KeyLabel, nameof(ModelInput.Label));
        var labelTransformer = labelEstimator.Fit(trainingData);
        var preparedValidationData = labelTransformer.Transform(validationData);

        Directory.CreateDirectory(options.WorkspacePath);
        var trainerOptions = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = nameof(ModelInput.Image),
            LabelColumnName = KeyLabel,
            ValidationSet = preparedValidationData,
            Arch = options.Architecture,
            Epoch = options.Epochs,
            BatchSize = options.BatchSize,
            LearningRate = options.LearningRate,
            WorkspacePath = options.WorkspacePath,
            ReuseTrainSetBottleneckCachedValues = true,
            ReuseValidationSetBottleneckCachedValues = true,
            TestOnTrainSet = false,
            MetricsCallback = metrics => Console.WriteLine($"[Epoch] {metrics}")
        };

        var pipeline = labelEstimator
            .Append(mlContext.MulticlassClassification.Trainers.ImageClassification(trainerOptions))
            .Append(mlContext.Transforms.Conversion.MapKeyToValue(
                nameof(PredictionRow.PredictedLabelValue), "PredictedLabel"));

        var trainingTimer = Stopwatch.StartNew();
        var model = pipeline.Fit(trainingData);
        trainingTimer.Stop();

        var evaluationTimer = Stopwatch.StartNew();
        var predictions = model.Transform(testData);
        var metrics = mlContext.MulticlassClassification.Evaluate(
            predictions, KeyLabel, "Score", "PredictedLabel");
        var report = ModelEvaluator.Build(metrics, mlContext.Data.CreateEnumerable<PredictionRow>(predictions, false));
        evaluationTimer.Stop();

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(options.ModelPath))!);
        mlContext.Model.Save(model, trainingData.Schema, options.ModelPath);

        var engine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelPrediction>(model);
        _ = engine.Predict(testRows[0]);
        var inferenceTimer = Stopwatch.StartNew();
        const int inferenceRuns = 10;
        for (var index = 0; index < inferenceRuns; index++)
            _ = engine.Predict(testRows[index % testRows.Count]);
        inferenceTimer.Stop();

        var modelInfo = new ModelInfo(
            "1.0.0",
            DateTimeOffset.UtcNow,
            Path.GetFileName(options.ModelPath),
            FileHashCalculator.CalculateSha256(options.ModelPath),
            new FileInfo(options.ModelPath).Length,
            ".NET 10.0",
            "6.0.0",
            "6.0.0",
            "2.10.0",
            options.Architecture.ToString(),
            options.Epochs,
            options.BatchSize,
            options.LearningRate,
            options.Seed,
            manifest.DatasetName,
            manifest.SourceUrl,
            manifest.License,
            ProjectInfo.PlannedCategories,
            Counts(manifest, DatasetSplit.Train),
            Counts(manifest, DatasetSplit.Validation),
            Counts(manifest, DatasetSplit.Test),
            trainingRows.Count,
            validationRows.Count,
            testRows.Count,
            trainingTimer.Elapsed.TotalSeconds,
            evaluationTimer.Elapsed.TotalSeconds,
            inferenceTimer.Elapsed.TotalMilliseconds / inferenceRuns,
            report);

        SaveJson(report, options.EvaluationPath);
        SaveJson(modelInfo, options.ModelInfoPath);
        return new(options.ModelPath, report, modelInfo);
    }

    private static IReadOnlyDictionary<string, int> Counts(DatasetManifest manifest, DatasetSplit split) =>
        ProjectInfo.PlannedCategories.ToDictionary(
            category => category,
            category => manifest.Entries.Count(entry => entry.Split == split && entry.Label == category));

    private static void SaveJson<T>(T value, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path, JsonSerializer.Serialize(value, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        }) + Environment.NewLine);
    }
}
