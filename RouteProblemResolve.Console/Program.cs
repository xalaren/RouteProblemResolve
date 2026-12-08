using System.Diagnostics;
using RouteProblemResolve;

const int maxVisitTime = 6;

Visit[] visits =
[
    new("Konigsberg Cathedral on Kant Island", 2.0, 1),
    new("Fishing Village", 1.5, 2),
    new("Kaliningrad Regional Amber Museum", 1.5, 3),
    new("Friedland Gate Museum", 1.0, 4),
    new("King's Gate", 1.0, 5),
    new("Kaliningrad Zoo", 2.5, 6),
    new("Brandenburg Gate", 0.5, 7),
    new("Victory Square", 0.5, 8)
];

Route fullRoute = new Route(visits);

Console.WriteLine($"Places:\n{fullRoute}\n");

var stopwatch = new Stopwatch();

Console.WriteLine("Loop variant: ");

stopwatch.Start();
Route optimalRouteLoop = Resolver.ComputeRoute(maxVisitTime, visits, false);
stopwatch.Stop();

Console.WriteLine($"{optimalRouteLoop}\nCompute time: {stopwatch.Elapsed.TotalSeconds:F3} s.\n");


Console.WriteLine("Recursive variant: ");
stopwatch.Reset();
stopwatch.Start();
Route optimalRouteRecursive = Resolver.ComputeRoute(maxVisitTime, visits, false);
stopwatch.Stop();

Console.WriteLine($"{optimalRouteRecursive}\nCompute time: {stopwatch.Elapsed.TotalSeconds:F3} s.");