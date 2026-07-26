using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Application.Extensions;

public static class PlayTypeExtensions
{
    public static PlayType ToPlayType(this string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Tipo da peça é obrigatório.");

        return value.Trim().ToLowerInvariant() switch
        {
            "tragedy" => PlayType.Tragedy,

            "comedy" => PlayType.Comedy,

            "historical" => PlayType.Historical,

            _ => throw new ArgumentException(
                $"Tipo '{value}' inválido.")
        };
    }
}