using TheatricalPlayers.Application;
using TheatricalPlayers.Infrastructure;

namespace TheatricalPlayers.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationLayers(this IServiceCollection services)
    {
        services.AddApplication();
        //services.AddInfrastructure();
        return services;
    }
}
