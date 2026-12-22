using System.ComponentModel;

namespace Cleaner {
    public partial class CleanOption : UserControl {
        public CleanOption() {
            InitializeComponent();
        }

        private void worker_ProgressChanged(object sender, ProgressChangedEventArgs e) {
            Progress = e.ProgressPercentage;
        }

        private void worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e) {
            this.progressLabel.Font = new Font(this.progressLabel.Font, FontStyle.Bold);
            this.progressLabel.ForeColor = Color.Green;
            this.StatusText = "Готово";
        }
    }
}
