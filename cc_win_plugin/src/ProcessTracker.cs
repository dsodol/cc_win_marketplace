namespace CcWin;

public class ProcessTracker
{
    private readonly HashSet<int> _trackedPids = new();

    public void Track(int pid) => _trackedPids.Add(pid);
    public bool IsTracked(int pid) => _trackedPids.Contains(pid);
    public void Remove(int pid) => _trackedPids.Remove(pid);
}
