using System.Diagnostics;
using System.ComponentModel;

namespace Cleaner;

internal class ExternProcessWork : IWork {
    ProcessStartInfo _process;

    public ExternProcessWork(string path, params IEnumerable<string> args) {
        _process = new(
            fileName: path,
            arguments: args
        ) {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
    }

    public void Work(object _worker, DoWorkEventArgs data) {
        var worker = (_worker as BackgroundWorker)!;

        using var p = Process.Start(_process)!;
        p.WaitForExit();

        worker.ReportProgress(1);
    }
}
