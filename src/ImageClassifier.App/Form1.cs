namespace ImageClassifier.App;

using ImageClassifier.Core.Exceptions;

public partial class Form1 : Form
{
    private readonly ClassificationController _controller;
    private Image? _previewImage;
    private bool _isBusy;

    public Form1(ClassificationController controller)
    {
        _controller = controller;
        InitializeComponent();
        UpdateActionState();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (!_controller.IsModelAvailable)
            ShowStatus(_controller.ModelError ?? "Model kullanılamıyor.", isError: true);
        else
            ShowStatus("Model hazır. Sınıflandırmak için bir görüntü seçin.");
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        ReplacePreview(null);
        base.OnFormClosed(e);
    }

    private void SelectImageButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Sınıflandırılacak görüntüyü seçin",
            Filter = "Desteklenen görüntüler|*.jpg;*.jpeg;*.png|JPEG görüntüleri|*.jpg;*.jpeg|PNG görüntüleri|*.png",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        var validation = _controller.SelectImage(dialog.FileName);
        if (!validation.IsValid)
        {
            ClearResults();
            ReplacePreview(null);
            selectedFileLabel.Text = "Geçerli bir dosya seçilmedi.";
            ShowStatus(validation.Error ?? "Görüntü doğrulanamadı.", isError: true);
            UpdateActionState();
            return;
        }

        try
        {
            ReplacePreview(LoadImageWithoutLock(dialog.FileName));
            selectedFileLabel.Text = $"Seçilen dosya: {Path.GetFileName(dialog.FileName)}";
            ClearResults();
            ShowStatus("Görüntü hazır. Tahmin Et düğmesine basın.");
        }
        catch (Exception)
        {
            _controller.ClearSelection();
            ReplacePreview(null);
            ShowStatus("Görüntü önizlemesi oluşturulamadı.", isError: true);
        }
        UpdateActionState();
    }

    private async void PredictButton_Click(object? sender, EventArgs e)
    {
        if (_isBusy || !_controller.CanPredict)
            return;

        SetBusy(true);
        ShowStatus("Görüntü sınıflandırılıyor...");
        try
        {
            var result = await _controller.PredictAsync();
            predictedCategoryValue.Text = result.PredictedCategory;
            confidenceValue.Text = result.Confidence is { } confidence
                ? $"%{confidence * 100:F1}"
                : "Kullanılamıyor";
            durationValue.Text = $"{result.InferenceDuration.TotalMilliseconds:F1} ms";
            scoreListView.Items.Clear();
            foreach (var score in result.Scores)
            {
                var item = new ListViewItem(score.Label);
                item.SubItems.Add($"%{score.Score * 100:F1}");
                scoreListView.Items.Add(item);
            }
            ShowStatus("Tahmin başarıyla tamamlandı.");
        }
        catch (Exception exception) when (exception is InvalidOperationException or ArgumentException or ImagePredictionException)
        {
            ClearResults();
            ShowStatus(exception.Message, isError: true);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        _controller.ClearSelection();
        ReplacePreview(null);
        selectedFileLabel.Text = "Henüz görüntü seçilmedi.";
        ClearResults();
        ShowStatus(_controller.IsModelAvailable
            ? "Seçim temizlendi. Yeni bir görüntü seçebilirsiniz."
            : _controller.ModelError ?? "Model kullanılamıyor.", !_controller.IsModelAvailable);
        UpdateActionState();
    }

    private void SetBusy(bool busy)
    {
        _isBusy = busy;
        UseWaitCursor = busy;
        selectImageButton.Enabled = !busy;
        clearButton.Enabled = !busy && _controller.SelectedImagePath is not null;
        predictButton.Enabled = !busy && _controller.CanPredict;
    }

    private void UpdateActionState()
    {
        predictButton.Enabled = !_isBusy && _controller.CanPredict;
        clearButton.Enabled = !_isBusy && _controller.SelectedImagePath is not null;
    }

    private void ClearResults()
    {
        predictedCategoryValue.Text = "—";
        confidenceValue.Text = "—";
        durationValue.Text = "—";
        scoreListView.Items.Clear();
    }

    private void ShowStatus(string message, bool isError = false)
    {
        statusLabel.Text = message;
        statusLabel.ForeColor = isError ? Color.Firebrick : Color.FromArgb(30, 86, 63);
    }

    private void ReplacePreview(Image? image)
    {
        pictureBox.Image = null;
        _previewImage?.Dispose();
        _previewImage = image;
        pictureBox.Image = image;
    }

    private static Image LoadImageWithoutLock(string path)
    {
        using var stream = File.OpenRead(path);
        using var source = Image.FromStream(stream);
        return new Bitmap(source);
    }
}
