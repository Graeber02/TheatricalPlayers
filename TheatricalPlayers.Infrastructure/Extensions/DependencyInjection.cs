using Microsoft.Extensions.DependencyInjection;
using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Application.Services;
using TheatricalPlayers.Domain.Calculators;
using TheatricalPlayers.Domain.Factories;
using TheatricalPlayers.Domain.Interfaces;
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

        services.AddScoped<IStatementBuilder, TextStatementBuilder>();
        services.AddScoped<IStatementBuilder, XmlStatementBuilder>();

        services.AddScoped<IStatementBuilderFactory,
            StatementBuilderFactory>();

        services.AddScoped<IStatementService,
            StatementService>();

        services.AddScoped<IPerformanceCalculator, TragedyCalculator>();
        services.AddScoped<IPerformanceCalculator, ComedyCalculator>();
        services.AddScoped<IPerformanceCalculator, HistoricalCalculator>();

        services.AddScoped<IPerformanceCalculatorFactory,
            PerformanceCalculatorFactory>();

        return services;
    }
}