using Netcompany.Net.Cqs;
using Netcompany.Net.ErrorHandling;
using Netcompany.Net.Logging.Serilog;
using Netcompany.Net.UnitOfWork;
using Netcompany.Net.Validation;
using RoutePlanning.Application;
using RoutePlanning.Domain.Locations.Services;
using RoutePlanning.Domain.Locations.Services.Factories;
using RoutePlanning.Infrastructure;

namespace RoutePlanning.Client.Web;

public sealed class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRoutePlanningInfrastructure(builder.Configuration);
        builder.Services.AddRoutePlanningApplication();

        // Add new services for route planning
        builder.Services.AddScoped<IExternalTransportService, ExternalTransportService>();
        builder.Services.AddScoped<RouteServiceFactory>();

        builder.Services.AddCqs<Program>(options => options.UseValidation().UseUnitOfWork());
        builder.Services.AddUnhandledExceptionMiddleware();
        builder.Services.AddValidationMiddleware();

        builder.Services.AddRazorPages();
        builder.Services.AddServerSideBlazor();

        // Add API support
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new() { Title = "Route Planning API", Version = "v1" });
        });

        builder.Services.AddSimpleAuthentication();
        builder.Services.AddApiTokenAuthorization(builder.Configuration);

        builder.Host.ConfigureNetcompanyLoggingDefaults();

        var app = builder.Build();

        await DatabaseInitialization.SeedDatabase(app);

        // Add Swagger UI (only in development)
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Route Planning API v1");
                c.RoutePrefix = "swagger"; // Access at /swagger
            });
        }

        if (app.Environment.IsProduction())
        {
            app.UseUnhandledExceptionMiddleware();
        }

        app.UseValidationMiddleware();
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.MapControllers();
        app.MapBlazorHub();
        app.MapFallbackToPage("/_Host");

        app.Run();
    }
}
