using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Application.Interfaces;

// Responsável por obter as peças.
public interface IPlayRepository
{
    Task<Play?> GetByIdAsync(string id);

    Task<IReadOnlyCollection<Play>> GetAllAsync();
}