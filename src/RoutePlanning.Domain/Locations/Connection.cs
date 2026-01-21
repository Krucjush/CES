using System.Diagnostics;
using Netcompany.Net.DomainDrivenDesign.Models;

namespace RoutePlanning.Domain.Locations;

[DebuggerDisplay("{Source} --{Distance}({TransportMode})--> {Destination}")]
public sealed class Connection : Entity<Connection>
{
    public Connection(Location source, Location destination, Distance distance, TransportMode transportMode)
    {
        Source = source;
        Destination = destination;
        Distance = distance;
        TransportMode = transportMode;
    }

    private Connection()
    {
        Source = null!;
        Destination = null!;
        Distance = null!;
    }

    public Location Source { get; private set; }

    public Location Destination { get; private set; }

    public Distance Distance { get; private set; }

    public TransportMode TransportMode { get; private set; }

    public bool IsExternal => TransportMode != TransportMode.Land;
}
