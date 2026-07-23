using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Infrastructure.Repositories;

/// <summary>
/// Repositório em memória.
/// Futuramente poderá ser substituído por banco de dados.
/// </summary>
public class InMemoryPlayRepository : IPlayRepository
{
    private readonly List<Play> _plays =
    [
                new()
        {
            Id = "hamlet",
            Name = "Hamlet",
            Type = PlayType.Tragedy,
            Lines = 4024
        },
        new()
        {
            Id = "as-like",
            Name = "As You Like It",
            Type = PlayType.Comedy,
            Lines = 2670
        },
        new()
        {
            Id = "othello",
            Name = "Othello",
            Type = PlayType.Tragedy,
            Lines = 3560
        },
        new()
        {
            Id = "henry-v",
            Name = "Henry V",
            Type = PlayType.Historical,
            Lines = 3227
        },
        new()
        {
            Id = "king-john",
            Name = "King John",
            Type = PlayType.Historical,
            Lines = 2648
        },
        new()
        {
            Id = "richard-iii",
            Name = "Richard III",
            Type = PlayType.Historical,
            Lines = 3718
        }

    ];

    public Task<IReadOnlyCollection<Play>> GetAllAsync()
    {
        return Task.FromResult<IReadOnlyCollection<Play>>(_plays);
    }

    public Task<Play?> GetByIdAsync(string id)
    {
        return Task.FromResult(
            _plays.FirstOrDefault(x => x.Id == id));
    }
}