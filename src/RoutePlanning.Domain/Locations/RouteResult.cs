namespace RoutePlanning.Domain.Locations;

public class RouteResult
{
    public IReadOnlyList<RouteSegment> Segments { get; init; } = [];
    public Cost TotalCost { get; init; } = new(0);
    public TravelTime TotalTime { get; init; } = new(TimeSpan.Zero);
    public Distance TotalDistance { get; init; } = new(1);
    public bool IsValid => Segments.Any();
}
