using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Application.DTOs
{
    public class PlayInsert
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Type { get; set; }

        [Required]
        public int Lines { get; set; }
    }
}
