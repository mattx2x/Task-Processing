
namespace TaskProcessing;
public class TaskQueue
{
    public List<SimpleTask> Waiting = new();
    public List<int> WaitTimes = new();        // start - arrival
    public List<int> LengthsBeforeDispatch = new();
    public int TotalArrivals;

    private RandomGenerator rng;
    private double mean, sd;
    private int nextId = 1;

    public TaskQueue(double mean, double sd, int seed)
    {
        this.mean = mean;
        this.sd = sd;
        rng = new RandomGenerator(seed);
    }

    // Called by the TaskArrived event of every generator
    public void OnTaskArrived(string source, int tick)
    {
        Waiting.Add(new SimpleTask
        {
            Id = nextId++,
            Source = source,
            ArrivalTick = tick,
            Duration = Samplers.NormalDuration(rng, mean, sd)
        });
        TotalArrivals++;
    }

    // The selector (a delegate) 
    public SimpleTask? Take(Func<List<SimpleTask>, SimpleTask?> selector, int now)
    {
        SimpleTask? task = selector(Waiting);
        if (task == null) return null;
        Waiting.Remove(task);
        task.StartTime = now;
        WaitTimes.Add(now - task.ArrivalTick);
        return task;
    }
}