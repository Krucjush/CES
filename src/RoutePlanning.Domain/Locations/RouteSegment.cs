namespace RoutePlanning.Domain.Locations;

public class RouteSegment
{
    public required Connection Connection { get; init; }
    public required Cost Cost { get; init; }
    public required TravelTime Time { get; init; }
}
