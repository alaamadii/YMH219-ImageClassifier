using Microsoft.ML;
using ImageClassifier.Core.Validation;

namespace ImageClassifier.Training.MachineLearning;

public static class ModelArtifactLoader
{
    private static readonly ImageFileValidator ImageValidator = new();

    public static ModelPrediction Predict(string modelPath, string imagePath)
    {
        if (!File.Exists(modelPath))
            throw new FileNotFoundException("Model dosyası bulunamadı.", modelPath);
        var validation = ImageValidator.Validate(imagePath);
        if (!validation.IsValid)
            throw new InvalidDataException($"Görüntü okunamadı: {validation.Error}");

        var context = new MLContext(seed: 219);
        var model = context.Model.Load(modelPath, out _);
        var engine = context.Model.CreatePredictionEngine<ModelInput, ModelPrediction>(model);
        return engine.Predict(new ModelInput { Image = File.ReadAllBytes(imagePath) });
    }
}
