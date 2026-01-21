using Netcompany.Net.Cqs.Queries;
using RoutePlanning.Domain.Locations;

namespace RoutePlanning.Application.Locations.GetLocationsById;

public sealed record GetLocationByIdQuery(Guid LocationId) : IQuery<Location?>;
