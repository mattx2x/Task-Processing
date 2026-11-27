namespace TaskProcessing;

public interface ITaskGenerator
{
    event Action<string, int> TaskArrived;   // (source, arrival tick)
    void OnTick(int t);
}

public class UniformGenerator : ITaskGenerator
{
    public event Action<string, int>? TaskArrived;
    private RandomGenerator rng;
    private double threshold;

    public UniformGenerator(double threshold, int seed)
    {
        this.threshold = threshold;
        rng = new RandomGenerator(seed);
    }

    public void OnTick(int t)
    {
        int count = Samplers.UniformArrival(rng, threshold);
        for (int i = 0; i < count; i++) TaskArrived?.Invoke("Uniform", t);
    }
}

public class PoissonGenerator : ITaskGenerator
{
    public event Action<string, int>? TaskArrived;
    private RandomGenerator rng;
    private double lambda;
    private string name;

    public PoissonGenerator(string name, double lambda, int seed)
    {
        this.name = name;
        this.lambda = lambda;
        rng = new RandomGenerator(seed);
    }

    public void OnTick(int t)
    {
        int count = Samplers.Poisson(rng, lambda);
        for (int i = 0; i < count; i++) TaskArrived?.Invoke(name, t);
    }
}