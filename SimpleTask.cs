
namespace TaskProcessing;

public class SimpleTask
{
    public int Id { get; init; }
    public string Source { get; init; } = "";
    public int ArrivalTick { get; init; }
    public int Duration { get; init; }
    public int StartTime { get; set; }
    public int CompletionTime { get; set; }
}

// events

public class TickEventArgs : EventArgs
{
    public int Time { get; }
    public TickEventArgs(int time) { Time = time; }
}

public class TaskArrivedEventArgs : EventArgs
{
    public string Source { get; }
    public int ArrivalTick { get; }
    public TaskArrivedEventArgs(string source, int arrivalTick)
    { Source = source; ArrivalTick = arrivalTick; }
}