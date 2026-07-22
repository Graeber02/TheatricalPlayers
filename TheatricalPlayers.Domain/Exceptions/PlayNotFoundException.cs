namespace TheatricalPlayers.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando a peça não é encontrada.
/// </summary>
public sealed class PlayNotFoundException : Exception
{
    public PlayNotFoundException(string playId)
        : base($"A peça '{playId}' não foi encontrada.")
    {
    }
}