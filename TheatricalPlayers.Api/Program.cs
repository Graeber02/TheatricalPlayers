using System.Reflection;
using TheatricalPlayers.Api.Middlewares;
using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Application.Services;
using TheatricalPlayers.Infrastructure;
using TheatricalPlayers.Infrastructure.Data;
using TheatricalPlayers.Infrastructure.Extensions;
using TheatricalPlayers.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    DatabaseInitializer.Seed(db);
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();