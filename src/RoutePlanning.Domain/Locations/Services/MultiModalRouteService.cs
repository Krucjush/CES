using Microsoft.EntityFrameworkCore;

namespace RoutePlanning.Domain.Locations.Services;

public sealed class MultiModalRouteService : IRouteService
{
    private readonly IQueryable<Location> locations;
    private readonly IExternalTransportService externalTransport;

    public MultiModalRouteService(IQueryable<Location> locations, IExternalTransportService externalTransport)
    {
        this.locations = locations;
        this.externalTransport = externalTransport;
    }

    public async Task<RouteResult> CalculateOptimalRouteAsync(Location source, Location target, OptimizationMode mode)
    {
        var locations = this.locations.Include(l => l.Connections).ThenInclude(c => c.Destination);

        return mode switch
        {
            OptimizationMode.Optimal => await CalculateLandPreferredRoute(locations, source, target),
            OptimizationMode.Fastest => await CalculateFastestRoute(locations, source, target),
            OptimizationMode.Cheapest => await CalculateCheapestRoute(locations, source, target),
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };
    }

    private async Task<RouteResult> CalculateFastestRoute(IEnumerable<Location> locations, Location start, Location end)
    {
        return await CalculateRouteWithWeight(locations, start, end, async connection =>
        {
            if (connection.TransportMode == TransportMode.Land)
            {
                // Assume land transport: 1km = 1 minute (60 km/h average)
                return connection.Distance.Value / 60.0;
            }

            var (_, time) = await externalTransport.GetTransportInfoAsync(
                connection.Source, connection.Destination, connection.TransportMode);

            return time.Value.TotalHours;
        });
    }

    private async Task<RouteResult> CalculateCheapestRoute(IEnumerable<Location> locations, Location start, Location end)
    {
        return await CalculateRouteWithWeight(locations, start, end, async connection =>
        {
            if (connection.TransportMode == TransportMode.Land)
            {
                // Assume land transport: 1km = $1 (your internal cost)
                return (double)connection.Distance.Value;
            }

            var (cost, _) = await externalTransport.GetTransportInfoAsync(
                connection.Source, connection.Destination, connection.TransportMode);

            return (double)cost.Value;
        });
    }

    private async Task<RouteResult> CalculateRouteWithWeight(
        IEnumerable<Location> locations,
        Location start,
        Location end,
        Func<Connection, Task<double>> weightFunction)
    {
        var shortestConnections = await CalculateShortestConnectionsWithWeight(locations, start, end, weightFunction);
        var path = ConstructShortestPath(start, end, shortestConnections);

        return await BuildRouteResult(path);
    }

    private static async Task<Dictionary<Location, (Connection? SourceConnection, double Weight)>> CalculateShortestConnectionsWithWeight(
        IEnumerable<Location> locations,
        Location start,
        Location end,
        Func<Connection, Task<double>> weightFunction)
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
                await UpdateShortestConnectionsWithWeight(shortestConnections, location, connection, weightFunction);
            }

            unvisitedLocations.Remove(location);
        }

        return shortestConnections;
    }

    private static async Task UpdateShortestConnectionsWithWeight(
        Dictionary<Location, (Connection? SourceConnection, double Weight)> shortestConnections,
        Location location,
        Connection connection,
        Func<Connection, Task<double>> weightFunction)
    {
        var connectionWeight = await weightFunction(connection);
        var totalWeight = shortestConnections[location].Weight + connectionWeight;

        if (totalWeight < shortestConnections[connection.Destination].Weight)
        {
            shortestConnections[connection.Destination] = (SourceConnection: connection, Weight: totalWeight);
        }
    }

    private static IEnumerable<Connection> ConstructShortestPath(
        Location start,
        Location end,
        Dictionary<Location, (Connection? SourceConnection, double Weight)> sourceConnections)
    {
        var path = new List<Connection>();
        var location = end;

        while (location != start)
        {
            var shortestConnection = sourceConnections[location].SourceConnection!;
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
                segmentCost = new Cost(connection.Distance.Value); // $1 per km
                segmentTime = new TravelTime(TimeSpan.FromMinutes(connection.Distance.Value)); // 1 min per km
            }
            else
            {
                var (cost, time) = await externalTransport.GetTransportInfoAsync(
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

    private async Task<RouteResult> CalculateLandPreferredRoute(IEnumerable<Location> locations, Location start, Location end)
    {
        // First try land-only route
        var landOnlyRoute = await CalculateRouteWithWeight(locations, start, end, connection => Task.FromResult(connection.TransportMode == TransportMode.Land ?
                connection.Distance.Value : double.MaxValue));

        if (landOnlyRoute.IsValid)
        {
            return landOnlyRoute;
        }

        // Fallback to balanced cost/time optimization
        return await CalculateRouteWithWeight(locations, start, end, BalancedWeight);
    }

    private async Task<double> BalancedWeight(Connection connection)
    {
        if (connection.TransportMode == TransportMode.Land)
        {
            return connection.Distance.Value; // Balanced baseline
        }

        var (cost, time) = await externalTransport.GetTransportInfoAsync(
            connection.Source, connection.Destination, connection.TransportMode);

        // Normalize and balance cost vs time (tune these weights as needed)
        return ((double)cost.Value * 0.01 + time.Value.TotalMinutes * 0.1);
    }
}
