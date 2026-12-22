namespace Cleaner {
    partial class MainForm {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            flowLayoutPanel1 = new FlowLayoutPanel();
            cleanOption1 = new CleanOption();
            cleanOption2 = new CleanOption();
            cleanOption3 = new CleanOption();
            cleanOption4 = new CleanOption();
            cleanOption5 = new CleanOption();
            cleanOption6 = new CleanOption();
            cleanOption7 = new CleanOption();
            cleanOption8 = new CleanOption();
            runButton = new Button();
            cleanOption9 = new CleanOption();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Controls.Add(cleanOption1);
            flowLayoutPanel1.Controls.Add(cleanOption2);
            flowLayoutPanel1.Controls.Add(cleanOption3);
            flowLayoutPanel1.Controls.Add(cleanOption4);
            flowLayoutPanel1.Controls.Add(cleanOption5);
            flowLayoutPanel1.Controls.Add(cleanOption6);
            flowLayoutPanel1.Controls.Add(cleanOption7);
            flowLayoutPanel1.Controls.Add(cleanOption8);
            flowLayoutPanel1.Controls.Add(cleanOption9);
            flowLayoutPanel1.Controls.Add(runButton);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(0, 0, 0, 1000);
            flowLayoutPanel1.Size = new Size(580, 249);
            flowLayoutPanel1.TabIndex = 0;
            flowLayoutPanel1.WrapContents = false;
            // 
            // cleanOption1
            // 
            cleanOption1.AutoSize = true;
            cleanOption1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cleanOption1.BorderStyle = BorderStyle.FixedSingle;
            cleanOption1.Description = new string[]
    {
    "Очищает папку Appdata/Local/Temp от накопившихся файлов\r."
    };
            cleanOption1.Location = new Point(3, 3);
            cleanOption1.Name = "cleanOption1";
            cleanOption1.OptionName = "%temp%";
            cleanOption1.Picked = false;
            cleanOption1.Size = new Size(557, 83);
            cleanOption1.StatusText = "";
            cleanOption1.TabIndex = 0;
            cleanOption1.Load += cleanOption1_Load;
            // 
            // cleanOption2
            // 
            cleanOption2.AutoSize = true;
            cleanOption2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cleanOption2.BorderStyle = BorderStyle.FixedSingle;
            cleanOption2.Description = new string[]
    {
    "Очищает корзину"
    };
            cleanOption2.Location = new Point(3, 92);
            cleanOption2.Name = "cleanOption2";
            cleanOption2.OptionName = "Корзина";
            cleanOption2.Picked = false;
            cleanOption2.Size = new Size(557, 83);
            cleanOption2.StatusText = "";
            cleanOption2.TabIndex = 1;
            cleanOption2.Load += cleanOption2_Load;
            // 
            // cleanOption3
            // 
            cleanOption3.AutoSize = true;
            cleanOption3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cleanOption3.BorderStyle = BorderStyle.FixedSingle;
            cleanOption3.Description = new string[]
    {
    "Очищает глобальную папку временных файлов Windows/Temp.",
    "Только с правами администратора."
    };
            cleanOption3.Location = new Point(3, 181);
            cleanOption3.Name = "cleanOption3";
            cleanOption3.OptionName = "temp";
            cleanOption3.Picked = false;
            cleanOption3.Size = new Size(557, 83);
            cleanOption3.StatusText = "";
            cleanOption3.TabIndex = 2;
            cleanOption3.Load += cleanOption3_Load;
            // 
            // cleanOption4
            // 
            cleanOption4.AutoSize = true;
            cleanOption4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cleanOption4.BorderStyle = BorderStyle.FixedSingle;
            cleanOption4.Description = new string[]
    {
    "Очищает папку Windows/Software Distributions/Downloads\r",
    "Она содержит файлы обновлений.\r",
    "Очистка не ломает систему, а лишь очищает файлы\r",
    "(если нужно они просто скачаются заново).",
    "Только с правами администратора."
    };
            cleanOption4.Location = new Point(3, 270);
            cleanOption4.Name = "cleanOption4";
            cleanOption4.OptionName = "Обновления системы";
            cleanOption4.Picked = false;
            cleanOption4.Size = new Size(557, 83);
            cleanOption4.StatusText = "";
            cleanOption4.TabIndex = 3;
            cleanOption4.Load += cleanOption4_Load;
            // 
            // cleanOption5
            // 
            cleanOption5.AutoSize = true;
            cleanOption5.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cleanOption5.BorderStyle = BorderStyle.FixedSingle;
            cleanOption5.Description = new string[]
    {
    "Очищает Windows/Prefetch, где хранится статистика использования приложений.",
    "Только с правами администратора."
    };
            cleanOption5.Location = new Point(3, 359);
            cleanOption5.Name = "cleanOption5";
            cleanOption5.OptionName = "Статистика запуска приложений";
            cleanOption5.Picked = false;
            cleanOption5.Size = new Size(557, 83);
            cleanOption5.StatusText = "";
            cleanOption5.TabIndex = 4;
            cleanOption5.Load += cleanOption5_Load;
            // 
            // cleanOption6
            // 
            cleanOption6.AutoSize = true;
            cleanOption6.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cleanOption6.BorderStyle = BorderStyle.FixedSingle;
            cleanOption6.Description = new string[]
    {
    "Вызывает WSReset.exe, очищающий кэш Windows Store."
    };
            cleanOption6.Location = new Point(3, 448);
            cleanOption6.Name = "cleanOption6";
            cleanOption6.OptionName = "Кэш магазина Windows";
            cleanOption6.Picked = false;
            cleanOption6.Size = new Size(557, 83);
            cleanOption6.StatusText = "";
            cleanOption6.TabIndex = 5;
            cleanOption6.Load += cleanOption6_Load;
            // 
            // cleanOption7
            // 
            cleanOption7.AutoSize = true;
            cleanOption7.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cleanOption7.BorderStyle = BorderStyle.FixedSingle;
            cleanOption7.Description = new string[]
    {
    "Очищает кэш системы доменных имён на компьютере.",
    "Только с правами администратора."
    };
            cleanOption7.Location = new Point(3, 537);
            cleanOption7.Name = "cleanOption7";
            cleanOption7.OptionName = "Кэш DNS";
            cleanOption7.Picked = false;
            cleanOption7.Size = new Size(557, 83);
            cleanOption7.StatusText = "";
            cleanOption7.TabIndex = 6;
            cleanOption7.Load += cleanOption7_Load;
            // 
            // cleanOption8
            // 
            cleanOption8.AutoSize = true;
            cleanOption8.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cleanOption8.BorderStyle = BorderStyle.FixedSingle;
            cleanOption8.Description = new string[]
    {
    "Очищает папку %localappdata%/nvidia/glcache с кэшем NVIDIA.",
    "Не доступно на компьютерах без видеокарт NVIDIA."
    };
            cleanOption8.Location = new Point(3, 626);
            cleanOption8.Name = "cleanOption8";
            cleanOption8.OptionName = "Кэш NVIDIA";
            cleanOption8.Picked = false;
            cleanOption8.Size = new Size(557, 83);
            cleanOption8.StatusText = "";
            cleanOption8.TabIndex = 7;
            cleanOption8.Load += cleanOption8_Load;
            // 
            // runButton
            // 
            runButton.AutoSize = true;
            runButton.Location = new Point(3, 804);
            runButton.Name = "runButton";
            runButton.Size = new Size(557, 25);
            runButton.TabIndex = 1;
            runButton.Text = "Запустить";
            runButton.UseVisualStyleBackColor = true;
            runButton.Click += runButton_Click;
            // 
            // cleanOption9
            // 
            cleanOption9.AutoSize = true;
            cleanOption9.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cleanOption9.BorderStyle = BorderStyle.FixedSingle;
            cleanOption9.Description = new string[]
    {
    "Очищает кэш местоположений, временно отключая службу местоположения.",
    "Только с правами администратора."
    };
            cleanOption9.Location = new Point(3, 715);
            cleanOption9.Name = "cleanOption9";
            cleanOption9.OptionName = "Кэш местоположений";
            cleanOption9.Picked = false;
            cleanOption9.Size = new Size(557, 83);
            cleanOption9.StatusText = "";
            cleanOption9.TabIndex = 8;
            cleanOption9.Load += cleanOption9_Load;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 249);
            Controls.Add(flowLayoutPanel1);
            MaximizeBox = false;
            MaximumSize = new Size(596, 1024);
            MinimumSize = new Size(596, 288);
            Name = "MainForm";
            Text = "Очистка и оптимизация";
            Load += MainForm_Load;
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private CleanOption cleanOption1;
        private Button runButton;
        private CleanOption cleanOption2;
        private CleanOption cleanOption3;
        private CleanOption cleanOption4;
        private CleanOption cleanOption5;
        private CleanOption cleanOption6;
        private CleanOption cleanOption7;
        private CleanOption cleanOption8;
        private CleanOption cleanOption9;
    }
}
