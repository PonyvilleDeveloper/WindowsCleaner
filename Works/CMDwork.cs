using System.ComponentModel;
using System.Diagnostics;

namespace Cleaner;

internal class CMDwork : IWork {
    readonly ProcessStartInfo cmd;
    readonly IEnumerable<string> commands;

    public int TotalCnt { get => commands.Count(); }

    public CMDwork(IEnumerable<string> commands) {
        cmd = new("cmd") {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        this.commands = [..commands, "exit"];
    }

    public void Work(object _worker, DoWorkEventArgs data) {
        var worker = (_worker as BackgroundWorker)!;
        using var cmd = Process.Start(this.cmd)!;

        using(var input = cmd.StandardInput)
        for(var i = 0; i < TotalCnt; worker.ReportProgress(++i)) {
            input.WriteLine(commands.ElementAt(i));            
        }

        cmd.WaitForExit();
    }
}