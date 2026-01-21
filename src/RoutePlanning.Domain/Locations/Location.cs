using System.Diagnostics;
using Netcompany.Net.DomainDrivenDesign.Models;

namespace RoutePlanning.Domain.Locations;

[DebuggerDisplay("{Name}")]
public sealed class Location : AggregateRoot<Location>
{
    public Location(string name)
    {
        Name = name;
    }

    public string Name { get; set; }

    private readonly List<Connection> connections = [];

    public IReadOnlyCollection<Connection> Connections => connections.AsReadOnly();

    public Connection AddConnection(Location destination, int distance, TransportMode transportMode = TransportMode.Land)
    {
        Connection connection = new(this, destination, distance, transportMode);

        connections.Add(connection);

        return connection;
    }

    public Connection AddConnection(Location destination, int distance)
    {
        return AddConnection(destination, distance, TransportMode.Land);
    }
}
