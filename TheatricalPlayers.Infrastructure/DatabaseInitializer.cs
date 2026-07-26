using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;
using TheatricalPlayers.Infrastructure.Data;

namespace TheatricalPlayers.Infrastructure;

public static class DatabaseInitializer
{
    public static void Seed(AppDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Plays.Any())
            return;

        db.Plays.AddRange(
            new Play
            {
                Id = "hamlet",
                Name = "Hamlet",
                Type = PlayType.Tragedy,
                Lines = 4024
            },
            new Play
            {
                Id = "as-like",
                Name = "As You Like It",
                Type = PlayType.Comedy,
                Lines = 2670
            },
            new Play
            {
                Id = "othello",
                Name = "Othello",
                Type = PlayType.Tragedy,
                Lines = 3560
            },
            new Play
            {
                Id = "henry-v",
                Name = "Henry V",
                Type = PlayType.Historical,
                Lines = 3227
            }
        );

        db.SaveChanges();
    }
}