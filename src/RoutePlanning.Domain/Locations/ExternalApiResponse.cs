namespace RoutePlanning.Domain.Locations;

public sealed class ExternalApiResponse
{
    public decimal Distance { get; set; }
    public decimal Cost { get; set; }
    public double TimeInHours { get; set; }
}
