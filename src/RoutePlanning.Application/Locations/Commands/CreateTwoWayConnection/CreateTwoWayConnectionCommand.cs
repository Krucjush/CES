using Netcompany.Net.Cqs.Commands;
using Netcompany.Net.DomainDrivenDesign.Models;
using RoutePlanning.Domain.Locations;

namespace RoutePlanning.Application.Locations.Commands.CreateTwoWayConnection;

public sealed record CreateTwoWayConnectionCommand(
    EntityId<Guid, Location> LocationAId,
    EntityId<Guid, Location> LocationBId,
    int Distance) : ICommand;
