using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Domain.Extensions;

public static class PlayTypeExtensions
{
    public static PlayType ToPlayType(this string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("O tipo da peça é obrigatório.");

        if (!Enum.TryParse<PlayType>(value.Trim(), true, out var playType))
            throw new ArgumentException($"Tipo '{value}' não suportado.");

        return playType;
    }
}