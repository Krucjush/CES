namespace RoutePlanning.Domain.Locations.Services;

public sealed class FastestRouteService : AbstractDijkstraService
{
    public FastestRouteService(IQueryable<Location> locations, IExternalTransportService externalTransportService)
        : base(locations, externalTransportService)
    {
    }

    protected override async Task<double> CalculateWeight(Connection connection)
    {
        if (connection.TransportMode == TransportMode.Land)
        {
            // Land transport: 1 km/h
            return connection.Distance.Value; // hours
        }

        var (_, time) = await ExternalTransportService.GetTransportInfoAsync(
            connection.Source, connection.Destination, connection.TransportMode);

        return time.Value.TotalHours;
    }
}
