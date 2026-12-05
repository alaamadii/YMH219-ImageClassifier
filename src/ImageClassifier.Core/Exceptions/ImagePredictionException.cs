namespace ImageClassifier.Core.Exceptions;

public sealed class ImagePredictionException : Exception
{
    public ImagePredictionException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
