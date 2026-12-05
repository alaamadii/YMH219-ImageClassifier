using ImageClassifier.Core.Models;

namespace ImageClassifier.Core.Services;

public interface IImageClassifier
{
    PredictionResult Predict(string imagePath);
}
