namespace RoutePlanning.Domain.Locations.Services;

public class ExternalTransportService : IExternalTransportService
{
    public async Task<(Cost Cost, TravelTime Time)> GetTransportInfoAsync(Location source, Location destination, TransportMode mode)
    {
        return mode switch
        {
            TransportMode.Air => await GetAirTransportInfo(source, destination),
            TransportMode.Water => await GetWaterTransportInfo(source, destination),
            _ => throw new ArgumentException("Only external transport modes are supported.")
        };
    }

    private static async Task<(Cost Cost, TravelTime Time)> GetAirTransportInfo(Location source, Location destination)
    {
        await Task.Delay(50); // Simulate API call latency

        var estimatedDistance = EstimateDistance(source, destination);

        // Air transport: Expensive but very fast
        var baseCost = 500m;
        var costPerKm = 2m;
        var speedKmPerHour = 800;

        var cost = new Cost(baseCost + (costPerKm * estimatedDistance));
        var time = new TravelTime(TimeSpan.FromHours(estimatedDistance / (double)speedKmPerHour));

        return (cost, time);
    }

    private static async Task<(Cost Cost, TravelTime Time)> GetWaterTransportInfo(Location source, Location destination)
    {
        await Task.Delay(50); // Simulate API call latency

        var estimatedDistance = EstimateDistance(source, destination);

        // Water transport: Cheap but slow
        var baseCost = 50m;
        var costPerKm = 0.2m;
        var speedKmPerHour = 30;

        var cost = new Cost(baseCost + (costPerKm * estimatedDistance));
        var time = new TravelTime(TimeSpan.FromHours(estimatedDistance / (double)speedKmPerHour));

        return (cost, time);
    }

    // This function creates consistent, fake distances for testing
    private static int EstimateDistance(Location source, Location destination)
    {
        var hash = (source.Name + destination.Name).GetHashCode();
        return Math.Abs(hash % 1000) + 200; // Produces a predictable number between 200-1199
    }
}
