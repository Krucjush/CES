using Netcompany.Net.DomainDrivenDesign.Models;
using RoutePlanning.Domain.Locations;

namespace RoutePlanning.Application.Locations.Queries.SelectableLocationList;

public sealed record SelectableLocation(EntityId<Guid, Location> LocationId, string Name);
