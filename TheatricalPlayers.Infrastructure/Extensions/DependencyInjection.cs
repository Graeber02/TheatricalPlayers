using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Application.Services;
using TheatricalPlayers.Domain.Calculators;
using TheatricalPlayers.Domain.Factories;
using TheatricalPlayers.Domain.Interfaces;
using TheatricalPlayers.Infrastructure.Builders;
using TheatricalPlayers.Infrastructure.Data;
using TheatricalPlayers.Infrastructure.Factories;
using TheatricalPlayers.Infrastructure.Repositories;

namespace TheatricalPlayers.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
    this IServiceCollection services,
    IConfiguration configuration)
    {

        //var databasePath = Path.GetFullPath(
        //    Path.Combine(
        //        AppContext.BaseDirectory,
        //        "..",  // netX.X
        //        "..",  // Debug
        //        "..",  // bin
        //        "..",  // TheatricalPlayers.Api
        //        "TheatricalPlayers.db"));


        //Console.WriteLine(databasePath);//verificar se o sqlLite inicio na raiz do projeto

        //services.AddDbContext<AppDbContext>(options =>
        //    options.UseSqlite($"Data Source={databasePath}"));
        var databasePath = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "TheatricalPlayers.db"));

        var connectionString = $"Data Source={databasePath}";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IPlayRepository, SqlitePlayRepository>();

        services.AddScoped<IPlayService, PlayService>();


        services.AddScoped<IStatementBuilder, TextStatementBuilder>();
        services.AddScoped<IStatementBuilder, XmlStatementBuilder>();

        services.AddScoped<IStatementBuilderFactory, StatementBuilderFactory>();

        services.AddScoped<IStatementService, StatementService>();

        services.AddScoped<IPerformanceCalculator, TragedyCalculator>();
        services.AddScoped<IPerformanceCalculator, ComedyCalculator>();
        services.AddScoped<IPerformanceCalculator, HistoricalCalculator>();

        services.AddScoped<IPerformanceCalculatorFactory, PerformanceCalculatorFactory>();

        return services;
    }
}