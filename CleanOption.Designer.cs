using System.ComponentModel;

namespace Cleaner;

partial class CleanOption {
    private CheckBox optionPicker;
    private TextBox descriptionBox;
    private ProgressBar progressBar;
    private System.ComponentModel.BackgroundWorker worker;
    private Label progressLabel;

    public int TotalCount {
        get => progressBar.Maximum;
        internal set {
            progressBar.Maximum = value;
            StatusText = $"0 / {value}";
        }
    }

    public int Progress {
        get => progressBar.Value;
        internal set {
            progressBar.Value = value;
            StatusText = $"{value} / {TotalCount}";
        }
    }

    public string StatusText {
        get => progressLabel.Text;
        set => progressLabel.Text = value;
    }

    public new bool Enabled {
        get => optionPicker.Enabled;
        set => optionPicker.Enabled = value;
    }

    public DoWorkEventHandler Work {
        set => this.worker.DoWork += value;
    }

    public string OptionName {
        get => optionPicker.Text;
        set => optionPicker.Text = value;
    }

    public string[] Description {
        get => descriptionBox.Text.Split("\r\n");
        set => descriptionBox.Text = string.Join("\r\n", value ?? []);
    }

    public bool Picked {
        get => optionPicker.Checked;
        set => optionPicker.Checked = value;
    }

    public void Start() {
        if(this.Enabled && this.Picked) {
            worker.RunWorkerAsync();
            this.Enabled = false;
        }
    }

    #region Код, автоматически созданный конструктором компонентов

    /// <summary> 
    /// Требуемый метод для поддержки конструктора — не изменяйте 
    /// содержимое этого метода с помощью редактора кода.
    /// </summary>
    private void InitializeComponent() {
        optionPicker = new CheckBox();
        descriptionBox = new TextBox();
        progressBar = new ProgressBar();
        worker = new BackgroundWorker();
        progressLabel = new Label();
        SuspendLayout();
        // 
        // optionPicker
        // 
        optionPicker.AutoSize = true;
        optionPicker.Location = new Point(3, 3);
        optionPicker.Name = "optionPicker";
        optionPicker.Size = new Size(93, 19);
        optionPicker.TabIndex = 0;
        optionPicker.Text = "optionName";
        optionPicker.UseVisualStyleBackColor = true;
        // 
        // descriptionBox
        // 
        descriptionBox.Location = new Point(219, 3);
        descriptionBox.Multiline = true;
        descriptionBox.Name = "descriptionBox";
        descriptionBox.ReadOnly = true;
        descriptionBox.ScrollBars = ScrollBars.Vertical;
        descriptionBox.Size = new Size(333, 46);
        descriptionBox.TabIndex = 1;
        // 
        // progressBar
        // 
        progressBar.Location = new Point(3, 55);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(549, 23);
        progressBar.TabIndex = 2;
        // 
        // worker
        // 
        worker.WorkerReportsProgress = true;
        worker.ProgressChanged += worker_ProgressChanged;
        worker.RunWorkerCompleted += worker_RunWorkerCompleted;
        // 
        // progressLabel
        // 
        progressLabel.Anchor = AnchorStyles.Bottom;
        progressLabel.BackColor = Color.Transparent;
        progressLabel.Font = new Font("Segoe UI", 9F);
        progressLabel.Location = new Point(3, 25);
        progressLabel.Margin = new Padding(0);
        progressLabel.Name = "progressLabel";
        progressLabel.Size = new Size(213, 24);
        progressLabel.TabIndex = 3;
        progressLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // CleanOption
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(progressLabel);
        Controls.Add(progressBar);
        Controls.Add(descriptionBox);
        Controls.Add(optionPicker);
        Name = "CleanOption";
        Size = new Size(555, 81);
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary> 
    /// Обязательная переменная конструктора.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Освободить все используемые ресурсы.
    /// </summary>
    /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
    protected override void Dispose(bool disposing) {
        if(disposing && (components != null)) {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #endregion

}
