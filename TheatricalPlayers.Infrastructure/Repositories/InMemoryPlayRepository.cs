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
            Lines = 3200
        },

        new()
        {
            Id = "as-like",
            Name = "As You Like It",
            Type = PlayType.Comedy,
            Lines = 2500
        },

        new()
        {
            Id = "othello",
            Name = "Othello",
            Type = PlayType.Tragedy,
            Lines = 2800
        },

        new()
        {
            Id = "alexander",
            Name = "Alexander",
            Type = PlayType.Historical,
            Lines = 4000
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