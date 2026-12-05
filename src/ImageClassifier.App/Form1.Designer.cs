namespace ImageClassifier.App;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        headerPanel = new Panel();
        subtitleLabel = new Label();
        titleLabel = new Label();
        imageGroupBox = new GroupBox();
        pictureBox = new PictureBox();
        selectedFileLabel = new Label();
        selectImageButton = new Button();
        clearButton = new Button();
        resultGroupBox = new GroupBox();
        scoreListView = new ListView();
        classColumn = new ColumnHeader();
        scoreColumn = new ColumnHeader();
        durationValue = new Label();
        durationLabel = new Label();
        confidenceValue = new Label();
        confidenceLabel = new Label();
        predictedCategoryValue = new Label();
        predictedCategoryLabel = new Label();
        predictButton = new Button();
        statusPanel = new Panel();
        statusLabel = new Label();
        headerPanel.SuspendLayout();
        imageGroupBox.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
        resultGroupBox.SuspendLayout();
        statusPanel.SuspendLayout();
        SuspendLayout();
        //
        // headerPanel
        //
        headerPanel.BackColor = Color.FromArgb(30, 86, 63);
        headerPanel.Controls.Add(subtitleLabel);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(0, 0);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(884, 80);
        headerPanel.TabIndex = 0;
        //
        // subtitleLabel
        //
        subtitleLabel.AutoSize = true;
        subtitleLabel.ForeColor = Color.FromArgb(219, 238, 228);
        subtitleLabel.Location = new Point(30, 50);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(349, 19);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "Plastic • Paper • Glass • Metal — ML.NET sınıflandırması";
        //
        // titleLabel
        //
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI Semibold", 19F, FontStyle.Bold);
        titleLabel.ForeColor = Color.White;
        titleLabel.Location = new Point(25, 10);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(345, 36);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Smart Waste Image Classifier";
        //
        // imageGroupBox
        //
        imageGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        imageGroupBox.Controls.Add(pictureBox);
        imageGroupBox.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        imageGroupBox.Location = new Point(20, 98);
        imageGroupBox.Name = "imageGroupBox";
        imageGroupBox.Padding = new Padding(12);
        imageGroupBox.Size = new Size(500, 260);
        imageGroupBox.TabIndex = 1;
        imageGroupBox.TabStop = false;
        imageGroupBox.Text = "Görüntü Önizleme";
        //
        // pictureBox
        //
        pictureBox.BackColor = Color.White;
        pictureBox.BorderStyle = BorderStyle.FixedSingle;
        pictureBox.Dock = DockStyle.Fill;
        pictureBox.Location = new Point(12, 30);
        pictureBox.Name = "pictureBox";
        pictureBox.Size = new Size(476, 218);
        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox.TabIndex = 0;
        pictureBox.TabStop = false;
        //
        // selectedFileLabel
        //
        selectedFileLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        selectedFileLabel.AutoEllipsis = true;
        selectedFileLabel.ForeColor = Color.DimGray;
        selectedFileLabel.Location = new Point(20, 370);
        selectedFileLabel.Name = "selectedFileLabel";
        selectedFileLabel.Size = new Size(500, 24);
        selectedFileLabel.TabIndex = 2;
        selectedFileLabel.Text = "Henüz görüntü seçilmedi.";
        //
        // selectImageButton
        //
        selectImageButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        selectImageButton.BackColor = Color.FromArgb(30, 86, 63);
        selectImageButton.FlatAppearance.BorderSize = 0;
        selectImageButton.FlatStyle = FlatStyle.Flat;
        selectImageButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        selectImageButton.ForeColor = Color.White;
        selectImageButton.Location = new Point(20, 397);
        selectImageButton.Name = "selectImageButton";
        selectImageButton.Size = new Size(154, 42);
        selectImageButton.TabIndex = 3;
        selectImageButton.Text = "Görüntü Seç";
        selectImageButton.UseVisualStyleBackColor = false;
        selectImageButton.Click += SelectImageButton_Click;
        //
        // clearButton
        //
        clearButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        clearButton.FlatStyle = FlatStyle.Flat;
        clearButton.Location = new Point(186, 397);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(118, 42);
        clearButton.TabIndex = 4;
        clearButton.Text = "Temizle";
        clearButton.UseVisualStyleBackColor = true;
        clearButton.Click += ClearButton_Click;
        //
        // resultGroupBox
        //
        resultGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        resultGroupBox.Controls.Add(scoreListView);
        resultGroupBox.Controls.Add(durationValue);
        resultGroupBox.Controls.Add(durationLabel);
        resultGroupBox.Controls.Add(confidenceValue);
        resultGroupBox.Controls.Add(confidenceLabel);
        resultGroupBox.Controls.Add(predictedCategoryValue);
        resultGroupBox.Controls.Add(predictedCategoryLabel);
        resultGroupBox.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        resultGroupBox.Location = new Point(540, 98);
        resultGroupBox.Name = "resultGroupBox";
        resultGroupBox.Padding = new Padding(16);
        resultGroupBox.Size = new Size(324, 260);
        resultGroupBox.TabIndex = 5;
        resultGroupBox.TabStop = false;
        resultGroupBox.Text = "Tahmin Sonucu";
        //
        // scoreListView
        //
        scoreListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        scoreListView.Columns.AddRange(new ColumnHeader[] { classColumn, scoreColumn });
        scoreListView.FullRowSelect = true;
        scoreListView.GridLines = true;
        scoreListView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        scoreListView.Location = new Point(16, 155);
        scoreListView.Name = "scoreListView";
        scoreListView.Size = new Size(292, 84);
        scoreListView.TabIndex = 6;
        scoreListView.UseCompatibleStateImageBehavior = false;
        scoreListView.View = View.Details;
        //
        // classColumn
        //
        classColumn.Text = "Kategori";
        classColumn.Width = 125;
        //
        // scoreColumn
        //
        scoreColumn.Text = "Skor";
        scoreColumn.TextAlign = HorizontalAlignment.Right;
        scoreColumn.Width = 75;
        //
        // durationValue
        //
        durationValue.AutoSize = true;
        durationValue.Font = new Font("Segoe UI", 10F);
        durationValue.Location = new Point(116, 127);
        durationValue.Name = "durationValue";
        durationValue.Size = new Size(22, 19);
        durationValue.TabIndex = 5;
        durationValue.Text = "—";
        //
        // durationLabel
        //
        durationLabel.AutoSize = true;
        durationLabel.Font = new Font("Segoe UI", 10F);
        durationLabel.ForeColor = Color.DimGray;
        durationLabel.Location = new Point(16, 127);
        durationLabel.Name = "durationLabel";
        durationLabel.Size = new Size(82, 19);
        durationLabel.TabIndex = 4;
        durationLabel.Text = "Inference:";
        //
        // confidenceValue
        //
        confidenceValue.AutoSize = true;
        confidenceValue.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
        confidenceValue.ForeColor = Color.FromArgb(30, 86, 63);
        confidenceValue.Location = new Point(116, 94);
        confidenceValue.Name = "confidenceValue";
        confidenceValue.Size = new Size(27, 25);
        confidenceValue.TabIndex = 3;
        confidenceValue.Text = "—";
        //
        // confidenceLabel
        //
        confidenceLabel.AutoSize = true;
        confidenceLabel.Font = new Font("Segoe UI", 10F);
        confidenceLabel.ForeColor = Color.DimGray;
        confidenceLabel.Location = new Point(16, 99);
        confidenceLabel.Name = "confidenceLabel";
        confidenceLabel.Size = new Size(91, 19);
        confidenceLabel.TabIndex = 2;
        confidenceLabel.Text = "Güven skoru:";
        //
        // predictedCategoryValue
        //
        predictedCategoryValue.AutoSize = true;
        predictedCategoryValue.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
        predictedCategoryValue.ForeColor = Color.FromArgb(30, 86, 63);
        predictedCategoryValue.Location = new Point(15, 51);
        predictedCategoryValue.Name = "predictedCategoryValue";
        predictedCategoryValue.Size = new Size(42, 45);
        predictedCategoryValue.TabIndex = 1;
        predictedCategoryValue.Text = "—";
        //
        // predictedCategoryLabel
        //
        predictedCategoryLabel.AutoSize = true;
        predictedCategoryLabel.Font = new Font("Segoe UI", 10F);
        predictedCategoryLabel.ForeColor = Color.DimGray;
        predictedCategoryLabel.Location = new Point(16, 30);
        predictedCategoryLabel.Name = "predictedCategoryLabel";
        predictedCategoryLabel.Size = new Size(112, 19);
        predictedCategoryLabel.TabIndex = 0;
        predictedCategoryLabel.Text = "Tahmin edilen:";
        //
        // predictButton
        //
        predictButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        predictButton.BackColor = Color.FromArgb(217, 132, 52);
        predictButton.FlatAppearance.BorderSize = 0;
        predictButton.FlatStyle = FlatStyle.Flat;
        predictButton.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        predictButton.ForeColor = Color.White;
        predictButton.Location = new Point(714, 397);
        predictButton.Name = "predictButton";
        predictButton.Size = new Size(150, 47);
        predictButton.TabIndex = 6;
        predictButton.Text = "Tahmin Et";
        predictButton.UseVisualStyleBackColor = false;
        predictButton.Click += PredictButton_Click;
        //
        // statusPanel
        //
        statusPanel.BackColor = Color.White;
        statusPanel.BorderStyle = BorderStyle.FixedSingle;
        statusPanel.Controls.Add(statusLabel);
        statusPanel.Dock = DockStyle.Bottom;
        statusPanel.Location = new Point(0, 562);
        statusPanel.Name = "statusPanel";
        statusPanel.Size = new Size(884, 39);
        statusPanel.TabIndex = 7;
        //
        // statusLabel
        //
        statusLabel.AutoEllipsis = true;
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(0, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.Padding = new Padding(16, 8, 8, 0);
        statusLabel.Size = new Size(882, 37);
        statusLabel.TabIndex = 0;
        statusLabel.Text = "Uygulama hazırlanıyor...";
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(8F, 19F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(246, 248, 247);
        ClientSize = new Size(884, 601);
        Controls.Add(statusPanel);
        Controls.Add(predictButton);
        Controls.Add(resultGroupBox);
        Controls.Add(clearButton);
        Controls.Add(selectImageButton);
        Controls.Add(selectedFileLabel);
        Controls.Add(imageGroupBox);
        Controls.Add(headerPanel);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(820, 620);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 — Smart Waste Image Classifier";
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        imageGroupBox.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
        resultGroupBox.ResumeLayout(false);
        resultGroupBox.PerformLayout();
        statusPanel.ResumeLayout(false);
        statusPanel.BringToFront();
        ResumeLayout(false);
    }

    #endregion

    private Panel headerPanel;
    private Label titleLabel;
    private Label subtitleLabel;
    private GroupBox imageGroupBox;
    private PictureBox pictureBox;
    private Label selectedFileLabel;
    private Button selectImageButton;
    private Button clearButton;
    private GroupBox resultGroupBox;
    private Label predictedCategoryLabel;
    private Label predictedCategoryValue;
    private Label confidenceLabel;
    private Label confidenceValue;
    private Label durationLabel;
    private Label durationValue;
    private ListView scoreListView;
    private ColumnHeader classColumn;
    private ColumnHeader scoreColumn;
    private Button predictButton;
    private Panel statusPanel;
    private Label statusLabel;
}
