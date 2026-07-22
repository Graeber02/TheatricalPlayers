namespace TheatricalPlayers.Domain.Entities;

/// Representa uma apresentação.
public class Performance
{
    public string PlayId { get; set; } = string.Empty;

    public int Audience { get; set; }
}