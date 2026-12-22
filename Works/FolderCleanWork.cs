using System.ComponentModel;

namespace Cleaner; 

internal class FolderCleanWork : IWork {
    readonly DirectoryInfo _folder;
    readonly EnumerationOptions _enumerationOptions;
    readonly string _pattern;

    public int TotalEntriesCnt { get; }

    public FolderCleanWork(string path) {
        _folder = new(path);
        _enumerationOptions = new EnumerationOptions() {
            IgnoreInaccessible = true
        };
        _pattern = "*";

        TotalEntriesCnt = _folder.GetFileSystemInfos(_pattern, _enumerationOptions).Length;
    }

    public void Work(object _worker, DoWorkEventArgs data) {
        int cnt = 0;
        foreach(var entry in _folder.EnumerateFileSystemInfos(_pattern, _enumerationOptions)) try {
            entry.Delete();
        } catch(Exception err) {
#if DEBUG
            MessageBox.Show(
                text: err.Message + $"\nPath: {_folder.FullName}",
                caption: err.GetType().Name,
                MessageBoxButtons.OK, MessageBoxIcon.Error
            );
#endif
        } finally {
            (_worker as BackgroundWorker)!.ReportProgress(++cnt);
        }
    }
}
