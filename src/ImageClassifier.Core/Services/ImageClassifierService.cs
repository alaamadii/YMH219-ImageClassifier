using System.Diagnostics;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;
using ImageClassifier.Core.Validation;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Core.Services;

public sealed class ImageClassifierService : IImageClassifier, IDisposable
{
    private readonly object _predictionLock = new();
    private readonly PredictionEngine<PredictionInput, PredictionOutput> _predictionEngine;
    private readonly IImageFileValidator _imageValidator;
    private readonly IReadOnlyList<string> _scoreLabels;
    private bool _disposed;

    public ImageClassifierService(string modelPath, IImageFileValidator? imageValidator = null)
    {
        if (string.IsNullOrWhiteSpace(modelPath))
            throw new ModelLoadException("Model yolu belirtilmedi.");
        if (!File.Exists(modelPath))
            throw new ModelLoadException($"Model dosyası bulunamadı: {modelPath}");

        _imageValidator = imageValidator ?? new ImageFileValidator();
        try
        {
            var context = new MLContext(seed: 219);
            var model = context.Model.Load(modelPath, out _);
            var inputSchema = context.Data.LoadFromEnumerable(Array.Empty<PredictionInput>()).Schema;
            var outputSchema = model.GetOutputSchema(inputSchema);
            _scoreLabels = ReadScoreLabels(outputSchema);
            _predictionEngine = context.Model.CreatePredictionEngine<PredictionInput, PredictionOutput>(model);
        }
        catch (Exception exception) when (exception is not ModelLoadException)
        {
            throw new ModelLoadException("Model dosyası bozuk, uyumsuz veya yüklenemiyor.", exception);
        }
    }

    public PredictionResult Predict(string imagePath)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var validation = _imageValidator.Validate(imagePath);
        if (!validation.IsValid)
            throw new ArgumentException(validation.Error, nameof(imagePath));

        try
        {
            var imageBytes = File.ReadAllBytes(imagePath);
            PredictionOutput output;
            TimeSpan inferenceDuration;
            lock (_predictionLock)
            {
                ObjectDisposedException.ThrowIf(_disposed, this);
                var timer = Stopwatch.StartNew();
                output = _predictionEngine.Predict(new PredictionInput { Image = imageBytes });
                timer.Stop();
                inferenceDuration = timer.Elapsed;
            }

            if (!ProjectInfo.PlannedCategories.Contains(output.PredictedLabelValue, StringComparer.Ordinal))
                throw new InvalidDataException("Model beklenmeyen bir kategori üretti.");

            var scores = MapScores(output.Score);
            var predictedScore = scores.FirstOrDefault(score => score.Label == output.PredictedLabelValue)?.Score;
            var confidence = predictedScore is >= 0 and <= 1 && float.IsFinite(predictedScore.Value)
                ? predictedScore
                : null;

            return new(output.PredictedLabelValue, confidence, scores, inferenceDuration);
        }
        catch (Exception exception) when (exception is not ArgumentException and not ObjectDisposedException)
        {
            throw new ImagePredictionException("Görüntü sınıflandırılamadı.", exception);
        }
    }

    public void Dispose()
    {
        lock (_predictionLock)
        {
            if (_disposed)
                return;
            _predictionEngine.Dispose();
            _disposed = true;
        }
    }

    private IReadOnlyList<ClassScore> MapScores(IReadOnlyList<float> values)
    {
        if (values.Count != _scoreLabels.Count)
            return [];

        return _scoreLabels
            .Select((label, index) => new ClassScore(label, values[index]))
            .OrderByDescending(score => score.Score)
            .ToList();
    }

    private static IReadOnlyList<string> ReadScoreLabels(DataViewSchema outputSchema)
    {
        var scoreColumn = outputSchema.FirstOrDefault(column => column.Name == "Score");
        if (scoreColumn.Name != "Score")
            return [];

        VBuffer<ReadOnlyMemory<char>> slotNames = default;
        if (scoreColumn.Annotations.Schema.Any(column => column.Name == "SlotNames"))
        {
            scoreColumn.Annotations.GetValue("SlotNames", ref slotNames);
            var labels = slotNames.DenseValues().Select(value => value.ToString()).ToArray();
            if (labels.Length == ProjectInfo.PlannedCategories.Count &&
                labels.All(label => ProjectInfo.PlannedCategories.Contains(label, StringComparer.Ordinal)))
                return labels;
        }

        // Training orders rows by ProjectInfo.PlannedCategories before MapValueToKey.
        return ProjectInfo.PlannedCategories.ToArray();
    }
}
