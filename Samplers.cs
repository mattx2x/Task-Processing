
namespace TaskProcessing;

public class RandomGenerator
{
    private long state;
    public RandomGenerator(int seed) { state = seed; }
    public double NextDouble()
    {
        state = (16807 * state) % 2147483647;
        return (double)state / 2147483647;
    }
}

public static class Samplers
{
    public static int UniformArrival(RandomGenerator r, double max)
        => r.NextDouble() < max ? 1 : 0;

    public static int Poisson(RandomGenerator r, double lambda)
    {
        double limit = Math.Exp(-lambda), p = 1;
        int k = 0;
        do { k++; p *= r.NextDouble(); } while (p > limit);
        return k - 1;
    }

    public static int NormalDuration(RandomGenerator r, double mean, double sd)
    {
        double u1 = r.NextDouble(), u2 = r.NextDouble();
        double z = Math.Sqrt(-2 * Math.Log(u1))
                   * Math.Cos(2 * Math.PI * u2);
        return Math.Max(1, (int)Math.Round(mean + sd * z,
                                         MidpointRounding.AwayFromZero));
    }
}