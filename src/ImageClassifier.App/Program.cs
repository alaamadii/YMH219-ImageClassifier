namespace ImageClassifier.App;

using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Services;
using ImageClassifier.Core.Validation;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.DpiUnawareGdiScaled);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        ImageClassifierService? classifier = null;
        string? modelError = null;
        try
        {
            classifier = new ImageClassifierService(ModelPathResolver.Resolve());
        }
        catch (ModelLoadException exception)
        {
            modelError = exception.Message;
        }

        try
        {
            var controller = new ClassificationController(classifier, new ImageFileValidator(), modelError);
            Application.Run(new Form1(controller));
        }
        finally
        {
            classifier?.Dispose();
        }
    }
}
