namespace RoutePlanning.Domain.Locations.Services;

public sealed class CheapestRouteService : AbstractDijkstraService
{
    public CheapestRouteService(IQueryable<Location> locations, IExternalTransportService externalTransportService)
        : base(locations, externalTransportService)
    {
    }

    protected override async Task<double> CalculateWeight(Connection connection)
    {
        if (connection.TransportMode == TransportMode.Land)
        {
            // Land transport: $1 per km
            return connection.Distance.Value;
        }

        // Use the protected field from the base class
        var (cost, _) = await ExternalTransportService.GetTransportInfoAsync(
            connection.Source, connection.Destination, connection.TransportMode);

        return (double)cost.Value;
    }
}
