namespace TheatricalPlayers.Domain.Entities;

/// Representa uma fatura.
public class Invoice
{
    public string Customer { get; set; } = string.Empty;

    public IList<Performance> Performances { get; set; }
        = new List<Performance>();
}