namespace RoutePlanning.Domain.Locations.Services.Factories;

public class RouteServiceFactory
{
    private readonly IQueryable<Location> locations;
    private readonly IExternalTransportService externalTransportService;

    public RouteServiceFactory(IQueryable<Location> locations, IExternalTransportService externalTransportService)
    {
        this.locations = locations;
        this.externalTransportService = externalTransportService;
    }

    public IRouteService CreateService(OptimizationMode mode)
    {
        return mode switch
        {
            OptimizationMode.Optimal => new LandPreferredRouteService(locations, externalTransportService),
            OptimizationMode.Fastest => new FastestRouteService(locations, externalTransportService),
            OptimizationMode.Cheapest => new CheapestRouteService(locations, externalTransportService),
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };
    }
}
