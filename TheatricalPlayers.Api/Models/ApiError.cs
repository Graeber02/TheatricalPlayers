namespace TheatricalPlayers.Api.Models;

/// <summary>
/// Modelo padrão de erro.
/// </summary>
public class ApiError
{
    public int StatusCode { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }
}