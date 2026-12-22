using System.Security.Principal;
using System.Management;

namespace Cleaner;

public partial class MainForm : Form {
    internal readonly static bool HasAdminRights;

    private readonly static string Sysroot;

    static MainForm() {
        Sysroot = Environment.GetFolderPath(
            Environment.SpecialFolder.Windows
        );
        HasAdminRights = new WindowsPrincipal(
            WindowsIdentity.GetCurrent()
            ).IsInRole(
                WindowsBuiltInRole.Administrator
            )
        ;
    }

    readonly List<IWork> _works;

    public MainForm() {
        InitializeComponent();
        _works = new();
    }

    private static bool HasNVIDIACard {
        get {
            try {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController");
                foreach(ManagementObject obj in searcher.Get().Cast<ManagementObject>()) {
                    // Получаем имя видеокарты
                    string name = obj["Name"]?.ToString() ?? string.Empty;
                    // Проверяем, содержит ли имя упоминание NVIDIA (регистронезависимо)
                    if(name.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase)) {
                        return true;
                    }
                }
            } catch {
                return false; // Если WMI недоступен, возвращаем false
            }
            return false;
        }
    }

    private void MainForm_Load(object sender, EventArgs e) {
        bool quit = false;
        if(!HasAdminRights) {
            quit = MessageBox.Show(
                text: string.Join('\n', [
                    "Без прав администратора некоторые функции не могут работать.",
                    "Продолжить без прав администратора?"
                ]),
                caption: "Права администратора",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question
            ) == DialogResult.No;
        }

        if(quit) this.Close();
        else {
            cleanOption3.Enabled = HasAdminRights;
            cleanOption4.Enabled = HasAdminRights;
            cleanOption5.Enabled = HasAdminRights;
            cleanOption7.Enabled = HasAdminRights;
            cleanOption9.Enabled = HasAdminRights;
        }
        cleanOption6.Enabled = File.Exists(
            Path.Combine(Sysroot, "System32", "WSReset.exe")
        );
        cleanOption8.Visible = HasNVIDIACard;
    }

    private void runButton_Click(object sender, EventArgs e) {
        cleanOption1.Start();
        cleanOption2.Start();
        cleanOption3.Start();
        cleanOption4.Start();
        cleanOption5.Start();
        cleanOption6.Start();
        cleanOption7.Start();
        cleanOption8.Start();
        cleanOption9.Start();
    }

    private void AddFolderCleanWork(string path, CleanOption ui) {
        FolderCleanWork _work = new(path);
        _works.Add(_work);
        ui.Work = _work.Work!;
        ui.TotalCount = _work.TotalEntriesCnt;
    }

    private void AddProcessWork(string path, CleanOption ui, params IEnumerable<string> args) {
        ExternProcessWork _work = new(path, args);
        _works.Add(_work);
        ui.Work = _work.Work!;
        ui.TotalCount = 1;
        ui.StatusText = $"0 / 1";
    }

    private void AddCMDWork(IEnumerable<string> cmds, CleanOption ui) {
        CMDwork _work = new(cmds);
        _works.Add(_work);
        ui.Work = _work.Work!;
        ui.TotalCount = _work.TotalCnt;
        ui.StatusText = $"0 / {_work.TotalCnt}";
    }

    private void cleanOption1_Load(object sender, EventArgs e) => AddFolderCleanWork(
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "temp"
        ), cleanOption1
    );

    private void cleanOption2_Load(object sender, EventArgs e) {
        TrashCleanWork _work = new(this.Handle);
        _works.Add(_work);
        cleanOption2.Work = _work.Work!;
        cleanOption2.TotalCount = _work.TotalCnt;
    }

    private void cleanOption3_Load(object sender, EventArgs e) => AddFolderCleanWork(
        Path.Combine(
            Sysroot, "temp"
        ), cleanOption3
    );

    private void cleanOption4_Load(object sender, EventArgs e) => AddFolderCleanWork(
        Path.Combine(
            Sysroot, "SoftwareDistribution", "Download"
        ), cleanOption4
    );

    private void cleanOption5_Load(object sender, EventArgs e) => AddFolderCleanWork(
        Path.Combine(
            Sysroot, "Prefetch"
        ), cleanOption5
    );

    private void cleanOption6_Load(object sender, EventArgs e) => AddProcessWork(
        Path.Combine(
            Sysroot, "System32", "WSReset.exe"
        ), cleanOption6
    );

    private void cleanOption7_Load(object sender, EventArgs e) => AddProcessWork(
        "cmd", cleanOption7, [
            "/c", @"""ipconfig /flushdns"""
        ]
    );

    private void cleanOption8_Load(object sender, EventArgs e) => AddFolderCleanWork(
        path: Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData
            ),
            "nvidia", "glcache"
        ),
        ui: cleanOption8
    );

    private void cleanOption9_Load(object sender, EventArgs e) => AddCMDWork(
        [
            "net stop lfsvc",
            "rd /s /q \"%ProgramData%\\Microsoft\\Windows\\LfSvc\\Cache\"",
            "net start lfsvc"
        ], cleanOption9
    );
}
