using Microsoft.EntityFrameworkCore;
using Netcompany.Net.Cqs.Queries;
using RoutePlanning.Domain.Locations;

namespace RoutePlanning.Application.Locations.GetLocationsById;

public sealed class GetLocationByIdQueryHandler : IQueryHandler<GetLocationByIdQuery, Location?>
{
    private readonly IQueryable<Location> locations;

    public GetLocationByIdQueryHandler(IQueryable<Location> locations)
    {
        this.locations = locations;
    }

    public async Task<Location?> Handle(GetLocationByIdQuery request, CancellationToken cancellationToken)
    {
        var allLocation = await locations
            .Include(l => l.Connections)
            .ThenInclude(c => c.Destination)
            .ToListAsync(cancellationToken);

        return allLocation.FirstOrDefault(l => l.Id.Value == request.LocationId);
    }
}
