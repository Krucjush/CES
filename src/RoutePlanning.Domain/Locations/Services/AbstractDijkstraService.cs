using Microsoft.EntityFrameworkCore;

namespace RoutePlanning.Domain.Locations.Services;

public abstract class AbstractDijkstraService : IRouteService
{
    private readonly IQueryable<Location> locations;
    protected readonly IExternalTransportService ExternalTransportService;

    protected AbstractDijkstraService(IQueryable<Location> locations, IExternalTransportService externalTransportService)
    {
        this.locations = locations;
        ExternalTransportService = externalTransportService;
    }

    public async Task<RouteResult> CalculateOptimalRouteAsync(Location source, Location target, OptimizationMode mode = OptimizationMode.Optimal)
    {
        var allLocations = await locations.Include(l => l.Connections).ThenInclude(c => c.Destination).ToListAsync();
        var shortestConnections = await CalculateShortestConnections(allLocations, source, target);
        var path = ConstructShortestPath(source, target, shortestConnections);

        return await BuildRouteResult(path);
    }

    protected abstract Task<double> CalculateWeight(Connection connection);

    private async Task<Dictionary<Location, (Connection? SourceConnection, double Weight)>> CalculateShortestConnections(
        IEnumerable<Location> locations, Location start, Location end)
    {
        var shortestConnections = new Dictionary<Location, (Connection? SourceConnection, double Weight)>();
        var unvisitedLocations = locations.ToHashSet();

        foreach (var location in unvisitedLocations)
        {
            shortestConnections[location] = (SourceConnection: null, Weight: double.MaxValue);
        }

        shortestConnections[start] = (SourceConnection: null, Weight: 0);

        while (unvisitedLocations.Count > 0)
        {
            var location = unvisitedLocations.OrderBy(loc => shortestConnections[loc].Weight).First();

            if (location == end)
            {
                break;
            }

            foreach (var connection in location.Connections)
            {
                await UpdateShortestConnections(shortestConnections, location, connection);
            }

            unvisitedLocations.Remove(location);
        }

        return shortestConnections;
    }

    private async Task UpdateShortestConnections(
        Dictionary<Location, (Connection? SourceConnection, double Weight)> shortestConnections,
        Location location,
        Connection connection)
    {
        var connectionWeight = await CalculateWeight(connection);

        // Skip connections that are not allowed by this algorithm
        if (double.IsInfinity(connectionWeight) || connectionWeight == double.MaxValue)
        {
            return;
        }

        var totalWeight = shortestConnections[location].Weight + connectionWeight;

        if (totalWeight < shortestConnections[connection.Destination].Weight)
        {
            shortestConnections[connection.Destination] = (SourceConnection: connection, Weight: totalWeight);
        }
    }

    public static IEnumerable<Connection> ConstructShortestPath(
        Location start,
        Location end,
        Dictionary<Location, (Connection? SourceConnection, double Weight)> sourceConnections)
    {
        var path = new List<Connection>();
        var location = end;

        while (location != start)
        {
            var shortestConnection = sourceConnections[location].SourceConnection;
            if (shortestConnection == null)
            {
                // No path found
                return [];
            }

            path.Add(shortestConnection);
            location = shortestConnection.Source;
        }

        path.Reverse();
        return path;
    }

    private async Task<RouteResult> BuildRouteResult(IEnumerable<Connection> path)
    {
        var segments = new List<RouteSegment>();
        var totalCost = 0m;
        var totalTime = TimeSpan.Zero;
        var totalDistance = 0;

        foreach (var connection in path)
        {
            Cost segmentCost;
            TravelTime segmentTime;

            if (connection.TransportMode == TransportMode.Land)
            {
                // Land transport: 1 km/h, $1 per km
                segmentCost = new Cost(connection.Distance.Value);
                segmentTime = new TravelTime(TimeSpan.FromHours(connection.Distance.Value)); // 1 km/h
            }
            else
            {
                var (cost, time) = await ExternalTransportService.GetTransportInfoAsync(
                    connection.Source, connection.Destination, connection.TransportMode);
                segmentCost = cost;
                segmentTime = time;
            }

            segments.Add(new RouteSegment
            {
                Connection = connection,
                Cost = segmentCost,
                Time = segmentTime
            });

            totalCost += segmentCost.Value;
            totalTime = totalTime.Add(segmentTime.Value);
            totalDistance += connection.Distance.Value;
        }

        return new RouteResult
        {
            Segments = segments.AsReadOnly(),
            TotalCost = new Cost(totalCost),
            TotalTime = new TravelTime(totalTime),
            TotalDistance = new Distance(totalDistance)
        };
    }
}
