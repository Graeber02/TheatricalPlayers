using Microsoft.Extensions.DependencyInjection;
using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Application.Services;
using TheatricalPlayers.Infrastructure.Builders;
using TheatricalPlayers.Infrastructure.Factories;
using TheatricalPlayers.Infrastructure.Repositories;

namespace TheatricalPlayers.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<IPlayRepository,
            InMemoryPlayRepository>();

        services.AddScoped<TextStatementBuilder>();

        services.AddScoped<XmlStatementBuilder>();

        services.AddScoped<IStatementBuilderFactory,
            StatementBuilderFactory>();

        services.AddScoped<IStatementService,
            StatementService>();

        return services;
    }
}