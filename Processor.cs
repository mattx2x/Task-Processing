
namespace TaskProcessing;

public class Processor
{
    public string Name;
    public int BusyTicks, IdleTicks, Completed;
    public List<int> IdlePeriods = new();

    private Func<List<SimpleTask>, SimpleTask> selector;
    private SimpleTask current;
    private int remaining;
    private int idleRun;

    public Processor(string name, Func<List<SimpleTask>, SimpleTask> selector)
    {
        Name = name;
        this.selector = selector;
    }

    public void TryAssign(TaskQueue queue, int t)
    {
        if (current != null) return;
        current = queue.Take(selector, t);
        if (current != null) remaining = current.Duration;
    }

    public void Work(int t)
    {
        if (current == null)
        {
            IdleTicks++;
            idleRun++;
            return;
        }

        if (idleRun > 0) { IdlePeriods.Add(idleRun); idleRun = 0; }
        BusyTicks++;
        remaining--;
        if (remaining == 0)
        {
            current.CompletionTime = t + 1;
            Completed++;
            current = null;
        }
    }

    public void Finish()
    {
        if (idleRun > 0) { IdlePeriods.Add(idleRun); idleRun = 0; }
    }
}
