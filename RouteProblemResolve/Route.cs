using System.Collections;
using System.Text;

namespace RouteProblemResolve;

public class Route : IEnumerable<Visit>
{
    private const double DoubleFactor = 2.0;
    private readonly List<Visit> visits = new();
    public IReadOnlyCollection<Visit> Visits => visits;
    public int RoutePriority => visits.Sum(visit => visit.Priority);
    public int TotalHalfHourPeriod => visits.Sum(visit => visit.HalfHourPeriod);

    public Route(params Visit[] visits)
    {
        this.visits = visits.ToList();
    }

    public void Add(Visit visit)
    {
        visits.Add(visit);
    }

    public override string ToString()
    {
        StringBuilder stringBuilder = new StringBuilder();

        foreach (var visit in Visits)
        {
            stringBuilder.AppendLine(visit.ToString());
        }

        stringBuilder.AppendLine($"Time: {TotalHalfHourPeriod / DoubleFactor:F1} h.");
        stringBuilder.AppendLine("Priorities sum: " + RoutePriority);

        return stringBuilder.ToString();
    }

    public IEnumerator<Visit> GetEnumerator()
    {
        return visits.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
