using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Cleaner;

internal class TrashCleanWork : IWork {
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SHQUERYRBINFO {
        public int cbSize;
        public long i64Size;
        public long i64NumItems;
    }

    [Flags]
    private enum RecycleFlags : uint {
        SHERB_NOCONFIRMATION = 0x00000001,
        SHERB_NOPROGRESSUI = 0x00000002,
        SHERB_NOSOUND = 0x00000004
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHQueryRecycleBin(string pszRootPath, ref SHQUERYRBINFO pSHQueryRBInfo);

    [DllImport("Shell32.dll", CharSet = CharSet.Unicode)]
    private static extern uint SHEmptyRecycleBin(IntPtr hwnd, string? pszRootPath, RecycleFlags dwFlags);

    IntPtr _winHndl;

    public int TotalCnt { get; }

    public TrashCleanWork(IntPtr windowHandle) {
        _winHndl = windowHandle;
        SHQUERYRBINFO info = new() {
            cbSize = Marshal.SizeOf<SHQUERYRBINFO>()
        };
        
        TotalCnt = SHQueryRecycleBin(null!, ref info) == 0
            ? Convert.ToInt32(info.i64NumItems)
            : 0
        ;
    }

    public void Work(object _worker, DoWorkEventArgs data) {
        _ = SHEmptyRecycleBin(_winHndl, null, RecycleFlags.SHERB_NOCONFIRMATION | RecycleFlags.SHERB_NOSOUND);
        (_worker as BackgroundWorker)!.ReportProgress(TotalCnt);
    }
}
