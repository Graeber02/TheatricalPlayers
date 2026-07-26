using TheatricalPlayers.Application.DTOs;
using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Application.Interfaces;

public interface IPlayService
{
    Task AddAsync(PlayInsert insert);
    Task<IReadOnlyCollection<PlayDto>> listParts();
}