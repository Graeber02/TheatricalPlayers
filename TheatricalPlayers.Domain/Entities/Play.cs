using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Domain.Entities;

/// Representa uma peça teatral.
public class Play
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public PlayType Type { get; set; }

    public int Lines { get; set; }
}