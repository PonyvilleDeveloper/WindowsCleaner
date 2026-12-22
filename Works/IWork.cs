using System.ComponentModel;

namespace Cleaner; 
internal interface IWork {
    public void Work(object _worker, DoWorkEventArgs data);
}
