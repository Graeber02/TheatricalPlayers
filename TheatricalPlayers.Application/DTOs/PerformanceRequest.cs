using System.ComponentModel.DataAnnotations;

namespace TheatricalPlayers.Application.DTOs;

public class PerformanceRequest
{
    [Required]
    public string PlayId { get; set; } = string.Empty;

    [Range(1, int.MaxValue,
        ErrorMessage = "Audience deve ser maior que zero.")]
    public int Audience { get; set; }
}