using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Application.Interfaces;

// Responsável por obter as peças.
public interface IPlayRepository
{
    Task<Play?> GetByIdAsync(string id);

    Task<IReadOnlyCollection<Play>> GetAllAsync();
    Task AddAsync(Play play);
    Task<Play?> GetByNameAsync(string name);
    Task<IReadOnlyCollection<Play>> listParts();
}