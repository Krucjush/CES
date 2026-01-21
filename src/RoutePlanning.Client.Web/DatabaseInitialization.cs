using Microsoft.EntityFrameworkCore;
using Netcompany.Net.UnitOfWork;
using RoutePlanning.Domain.Locations;
using RoutePlanning.Domain.Users;
using RoutePlanning.Infrastructure.Database;

namespace RoutePlanning.Client.Web;

public static class DatabaseInitialization
{
    public static async Task SeedDatabase(WebApplication app)
    {
        using var serviceScope = app.Services.CreateScope();

        var context = serviceScope.ServiceProvider.GetRequiredService<RoutePlanningDatabaseContext>();

        // Use Migrate instead of EnsureCreated for real database
        await context.Database.MigrateAsync();

        var unitOfWorkManager = serviceScope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();
        await using var unitOfWork = unitOfWorkManager.Initiate();

        // Use Set<Location>() since you don't have explicit DbSet properties
        if (!await context.Set<Location>().AnyAsync())
        {
            await SeedUsers(context);
            await SeedLocationsAndRoutes(context);
        }

        unitOfWork.Commit();
    }

    private static async Task SeedLocationsAndRoutes(RoutePlanningDatabaseContext context)
    {
        // Mainland European cities (your land transport network)
        var berlin = new Location("Berlin");
        await context.AddAsync(berlin);

        var hamburg = new Location("Hamburg");
        await context.AddAsync(hamburg);

        var amsterdam = new Location("Amsterdam");
        await context.AddAsync(amsterdam);

        var brussels = new Location("Brussels");
        await context.AddAsync(brussels);

        var paris = new Location("Paris");
        await context.AddAsync(paris);

        var munich = new Location("Munich");
        await context.AddAsync(munich);

        // Island locations (require air/water transport)
        var london = new Location("London");
        await context.AddAsync(london);

        var dublin = new Location("Dublin");
        await context.AddAsync(dublin);

        var reykjavik = new Location("Reykjavik");
        await context.AddAsync(reykjavik);

        // Transport hubs
        var frankfurtAirport = new Location("Frankfurt Airport Hub");
        await context.AddAsync(frankfurtAirport);

        var rotterdamPort = new Location("Rotterdam Port Hub");
        await context.AddAsync(rotterdamPort);

        await context.SaveChangesAsync();

        // LAND NETWORK - Your core business (realistic European distances)
        CreateTwoWayConnection(berlin, hamburg, 290);
        CreateTwoWayConnection(hamburg, amsterdam, 360);
        CreateTwoWayConnection(amsterdam, brussels, 175);
        CreateTwoWayConnection(brussels, paris, 265);
        CreateTwoWayConnection(berlin, munich, 585);
        CreateTwoWayConnection(munich, paris, 685);

        // Additional land connections for better network
        CreateTwoWayConnection(berlin, brussels, 650);  // via highway
        CreateTwoWayConnection(hamburg, brussels, 460);
        CreateTwoWayConnection(amsterdam, paris, 430);

        // AIR CONNECTIONS (to transport hubs, then to islands)
        CreateTwoWayConnection(berlin, frankfurtAirport, 15, TransportMode.Air);      // Short hop to hub
        CreateTwoWayConnection(paris, frankfurtAirport, 12, TransportMode.Air);       // Short hop to hub  
        CreateTwoWayConnection(amsterdam, frankfurtAirport, 8, TransportMode.Air);    // Short hop to hub

        // From air hub to islands (realistic flight distances)
        CreateTwoWayConnection(frankfurtAirport, london, 650, TransportMode.Air);
        CreateTwoWayConnection(frankfurtAirport, dublin, 850, TransportMode.Air);
        CreateTwoWayConnection(frankfurtAirport, reykjavik, 1200, TransportMode.Air);

        // WATER CONNECTIONS (to port hub, then to islands)
        CreateTwoWayConnection(amsterdam, rotterdamPort, 25, TransportMode.Water);    // Short to port
        CreateTwoWayConnection(hamburg, rotterdamPort, 45, TransportMode.Water);      // Short to port
        CreateTwoWayConnection(brussels, rotterdamPort, 35, TransportMode.Water);     // Short to port

        // From port hub to islands (realistic ferry distances)
        CreateTwoWayConnection(rotterdamPort, london, 220, TransportMode.Water);      // North Sea ferry
        CreateTwoWayConnection(rotterdamPort, dublin, 480, TransportMode.Water);      // Longer ferry
        CreateTwoWayConnection(rotterdamPort, reykjavik, 950, TransportMode.Water);   // Long ferry route
    }

    private static async Task SeedUsers(RoutePlanningDatabaseContext context)
    {
        var alice = new User("alice", User.ComputePasswordHash("alice123!"));
        await context.AddAsync(alice);

        var bob = new User("bob", User.ComputePasswordHash("!CapableStudentCries25"));
        await context.AddAsync(bob);
    }

    private static void CreateTwoWayConnection(Location locationA, Location locationB, int distance, TransportMode transportMode = TransportMode.Land)
    {
        locationA.AddConnection(locationB, distance, transportMode);
        locationB.AddConnection(locationA, distance, transportMode);
    }
}
