namespace RouteProblemResolve;

public class Visit
{
    private const double DoubleFactor = 2.0;
    public Visit() { }

    public Visit(string placeName, double period, int priority)
    {
        PlaceName = placeName;
        Priority = priority;
        HalfHourPeriod = (int)(period * DoubleFactor);
    }

    public string PlaceName { get; } = string.Empty;
    public int Priority { get; }

    public int HalfHourPeriod { get; }

    public override string ToString()
    {
        return $"{PlaceName,-60}\t{HalfHourPeriod / DoubleFactor, 4} ч.\t{Priority,4}";
    }
}
