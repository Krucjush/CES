namespace RoutePlanning.Domain.Locations.Services;

public interface IExternalTransportService
{
    Task<(Cost Cost, TravelTime Time)> GetTransportInfoAsync(Location source, Location destination, TransportMode mode);
}
