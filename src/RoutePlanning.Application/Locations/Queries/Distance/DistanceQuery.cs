using Netcompany.Net.Cqs.Queries;
using Netcompany.Net.DomainDrivenDesign.Models;
using RoutePlanning.Domain.Locations;

namespace RoutePlanning.Application.Locations.Queries.Distance;

public sealed record DistanceQuery(
    EntityId<Guid, Location> SourceId,
    EntityId<Guid, Location> DestinationId) : IQuery<int>;
