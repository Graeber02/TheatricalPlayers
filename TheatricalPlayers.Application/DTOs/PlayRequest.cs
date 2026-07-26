using System.ComponentModel.DataAnnotations;
using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Application.DTOs;

public class PlayRequest
{
    [Required]
    public string Id { get; set; } = string.Empty;

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public PlayType Type { get; set; }

    public int Lines { get; set; }
}