namespace RoutePlanning.Domain.Locations.Services;

public interface IRouteService
{
    Task<RouteResult> CalculateOptimalRouteAsync(Location source, Location target, OptimizationMode mode);
}
