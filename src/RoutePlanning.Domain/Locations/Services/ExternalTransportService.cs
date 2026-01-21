using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace RoutePlanning.Domain.Locations.Services;

public class ExternalTransportService : IExternalTransportService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ExternalTransportService> _logger;

    // Inject HttpClient and ILogger for real API calls
    public ExternalTransportService(HttpClient httpClient, ILogger<ExternalTransportService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<(Cost Cost, TravelTime Time)> GetTransportInfoAsync(Location source, Location destination, TransportMode mode)
    {
        return mode switch
        {
            TransportMode.Air => await GetAirTransportInfo(source, destination),
            TransportMode.Water => await GetWaterTransportInfo(source, destination),
            _ => throw new ArgumentException("Only external transport modes are supported.")
        };
    }

    private async Task<(Cost Cost, TravelTime Time)> GetAirTransportInfo(Location source, Location destination)
    {
        // Example URL for a real API
        var apiUrl = $"https://api.air-vendor.com/quote?from={source.Name}&to={destination.Name}";

        try
        {
            // 1. Make the real HTTP call
            var apiResult = await _httpClient.GetFromJsonAsync<ExternalApiResponse>(apiUrl);

            if (apiResult is null)
            {
                throw new InvalidOperationException("Failed to get a valid response from the air transport API.");
            }

            // 2. Map the real API data to your domain objects
            var cost = new Cost(apiResult.Cost);
            // Assuming the API gives time in hours
            var time = new TravelTime(TimeSpan.FromHours(apiResult.TimeInHours));

            // You don't need distance here for the algorithm, but you could use it for display if needed.

            return (cost, time);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve air transport data for {Source} to {Destination}.", source.Name, destination.Name);
            // Decide on a fallback strategy: re-throw the exception to fail the route calculation,
            // or return a high-cost/high-time value to make this route undesirable.
            throw;
        }
    }

    private async Task<(Cost Cost, TravelTime Time)> GetWaterTransportInfo(Location source, Location destination)
    {
        var apiUrl = $"https://api.water-vendor.com/quote?from={source.Name}&to={destination.Name}";

        try
        {
            var apiResult = await _httpClient.GetFromJsonAsync<ExternalApiResponse>(apiUrl);

            if (apiResult is null)
            {
                throw new InvalidOperationException("Failed to get a valid response from the water transport API.");
            }

            var cost = new Cost(apiResult.Cost);
            var time = new TravelTime(TimeSpan.FromHours(apiResult.TimeInHours));

            return (cost, time);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve water transport data for {Source} to {Destination}.", source.Name, destination.Name);
            throw;
        }
    }
}
