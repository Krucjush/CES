namespace RoutePlanning.Domain.Locations.Services;

public sealed class LandPreferredRouteService : AbstractDijkstraService
{
    public LandPreferredRouteService(IQueryable<Location> locations, IExternalTransportService externalTransportService)
        : base(locations, externalTransportService)
    {
    }

    protected override async Task<double> CalculateWeight(Connection connection)
    {
        if (connection.TransportMode == TransportMode.Land)
        {
            // Prefer land transport - use distance as weight
            return connection.Distance.Value;
        }

        // Allow external transport but with heavy penalty to prefer land when possible
        var (cost, time) = await ExternalTransportService.GetTransportInfoAsync(
            connection.Source, connection.Destination, connection.TransportMode);

        // Heavy penalty to discourage external transport unless necessary
        // Normalize cost and time, then add penalty
        var normalizedWeight = ((double)cost.Value * 0.01 + time.Value.TotalHours);
        return normalizedWeight + 10000; // Large penalty but not infinite
    }
}
