using System;
using System.Collections.Generic;
using System.Linq;

namespace TaskProcessing;
public static class Program
{
    static SimpleTask? Fifo(List<SimpleTask> waiting) => waiting.FirstOrDefault();

    static SimpleTask? ShortestJob(List<SimpleTask> waiting) => waiting.OrderBy(x => x.Duration).FirstOrDefault();

    public static void Main()
    {
        // Parameters 
        int ticks = 1000;
        
        double uniformThreshold = 0.2; int uniformSeed = 100;
        double lambdaA = 0.2;          int seedA = 200;
        double lambdaB = 0.4;          int seedB = 400;

        double durMean = 1.5, durSd = 0.5; 
        int durSeed = 300;

        var queue = new TaskQueue(durMean, durSd, durSeed);

        var generators = new List<ITaskGenerator>
        {
            new UniformGenerator(uniformThreshold, uniformSeed),
            new PoissonGenerator("PoissonA", lambdaA, seedA),
            new PoissonGenerator("PoissonB", lambdaB, seedB),
        };

        // Tick event subscribe
        Action<int>? tick = null;
        foreach (var g in generators)
        {
            g.TaskArrived += queue.OnTaskArrived;
            tick += g.OnTick;
        }

        var p1 = new Processor("Processor 1 : FIFO", Fifo);
        var p2 = new Processor("Processor 2 : SJF", ShortestJob);

        // This loop is the clock
        for (int t = 0; t < ticks; t++)
        {
            tick?.Invoke(t);                                   // generators make tasks
            queue.LengthsBeforeDispatch.Add(queue.Waiting.Count);
            p1.TryAssign(queue, t);                            // P1 picks first
            p2.TryAssign(queue, t);                            // then P2
            p1.Work(t);
            p2.Work(t);
        }
        p1.Finish();
        p2.Finish();



        

        // Results
        Console.WriteLine("=== Queue ===");
        Console.WriteLine($"Total arrivals:       {queue.TotalArrivals}");
        Console.WriteLine($"Final queue length:   {queue.Waiting.Count}");
        Console.WriteLine($"Max queue length:     {queue.LengthsBeforeDispatch.Max()}");
        Console.WriteLine($"Max waiting time:     {(queue.WaitTimes.Any() ? queue.WaitTimes.Max().ToString() : "N/A")}");
        Console.WriteLine($"Average waiting time: {(queue.WaitTimes.Any() ? queue.WaitTimes.Average() : null)}");

        foreach (var p in new[] { p1, p2 })
        {
            Console.WriteLine();
            Console.WriteLine($"=== {p.Name} ===");
            Console.WriteLine($"Completed tasks:      {p.Completed}");
            Console.WriteLine($"Busy ticks:           {p.BusyTicks}");
            Console.WriteLine($"Idle ticks:           {p.IdleTicks}");
            Console.WriteLine($"Max idle period:      {(p.IdlePeriods.Any() ? p.IdlePeriods.Max().ToString() : "N/A")}");
            Console.WriteLine($"Average idle period:  {(p.IdlePeriods.Any() ? p.IdlePeriods.Average() : null)}");
            Console.WriteLine($"Utilization:          {(100.0 * p.BusyTicks / ticks)}%");
        }
    }
}
