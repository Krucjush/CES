using MediatR;
using Microsoft.AspNetCore.Components;
using RoutePlanning.Application.Locations.GetLocationsById;
using RoutePlanning.Application.Locations.Queries.SelectableLocationList;
using RoutePlanning.Domain.Locations;
using RoutePlanning.Domain.Locations.Services.Factories;

namespace RoutePlanning.Client.Web.Pages;

public sealed partial class DistanceCalculator
{
    private IEnumerable<SelectableLocation>? Locations { get; set; }
    private SelectableLocation? SelectedSource { get; set; }
    private SelectableLocation? SelectedDestination { get; set; }
    private Dictionary<OptimizationMode, RouteResult>? Routes { get; set; }
    private bool IsLoading { get; set; } = false;

    [Inject]
    private IMediator Mediator { get; set; } = default!;

    [Inject]
    private RouteServiceFactory RouteServiceFactory { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        Locations = await Mediator.Send(new SelectableLocationListQuery(), CancellationToken.None);
    }

    private async Task CalculateRoutes()
    {
        if (SelectedSource is not null && SelectedDestination is not null)
        {
            IsLoading = true;
            Routes = null;
            StateHasChanged();

            try
            {
                var sourceLocation = await GetLocationById(SelectedSource.LocationId.Value);
                var destinationLocation = await GetLocationById(SelectedDestination.LocationId.Value);

                if (sourceLocation != null && destinationLocation != null)
                {
                    Routes = new Dictionary<OptimizationMode, RouteResult>();

                    var optimalService = RouteServiceFactory.CreateService(OptimizationMode.Optimal);
                    var fastestService = RouteServiceFactory.CreateService(OptimizationMode.Fastest);
                    var cheapestService = RouteServiceFactory.CreateService(OptimizationMode.Cheapest);

                    Routes[OptimizationMode.Optimal] = await optimalService.CalculateOptimalRouteAsync(sourceLocation, destinationLocation, OptimizationMode.Optimal);
                    Routes[OptimizationMode.Fastest] = await fastestService.CalculateOptimalRouteAsync(sourceLocation, destinationLocation, OptimizationMode.Fastest);
                    Routes[OptimizationMode.Cheapest] = await cheapestService.CalculateOptimalRouteAsync(sourceLocation, destinationLocation, OptimizationMode.Cheapest);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error calculating routes: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
                StateHasChanged();
            }
        }
    }

    private async Task<Location?> GetLocationById(Guid locationId)
    {
        return await Mediator.Send(new GetLocationByIdQuery(locationId), CancellationToken.None);
    }

    private static string GetTransportBadgeClass(TransportMode mode)
    {
        return mode switch
        {
            TransportMode.Land => "badge-success",
            TransportMode.Air => "badge-primary",
            TransportMode.Water => "badge-info",
            _ => "badge-secondary"
        };
    }

    private static string GetTransportIcon(TransportMode mode)
    {
        return mode switch
        {
            TransportMode.Land => "🚛",
            TransportMode.Air => "✈️",
            TransportMode.Water => "🚢",
            _ => "❓"
        };
    }
}
