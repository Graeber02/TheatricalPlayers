using TheatricalPlayers.Application.DTOs;
using TheatricalPlayers.Application.Extensions;
using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Application.Services;

public class PlayService : IPlayService
{
    private readonly IPlayRepository _repository;

    public PlayService(IPlayRepository repository)
    {
        _repository = repository;
    }

    public async Task AddAsync(PlayInsert insert)
    {
        var existingPlay = await _repository.GetByNameAsync(insert.Name);

        if (existingPlay is not null)
        {
            throw new InvalidOperationException(
                $"A peça '{insert.Name}' já está cadastrada.");
        }

        var play = new Play
        {
            Name = insert.Name,
            Type = insert.Type.ToPlayType(),
            Lines = insert.Lines
        };

        await _repository.AddAsync(play);
    }

    public async Task<IReadOnlyCollection<PlayDto>> listParts()
    {
        var plays = await _repository.listParts();

        return plays
            .Select(p => new PlayDto
            {
                Id = p.Id,
                Name = p.Name,
                Type = p.Type.ToString(),
                Lines = p.Lines
            })
            .ToList();
    }
}