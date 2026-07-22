using System.ComponentModel.DataAnnotations;

namespace TheatricalPlayers.Application.DTOs;

public class InvoiceRequest
{
    [Required(ErrorMessage = "Cliente é obrigatório.")]
    public string Customer { get; set; } = string.Empty;

    [Required]
    [MinLength(1,
    ErrorMessage = "É necessário informar pelo menos uma apresentação.")]
    public IList<PerformanceRequest> Performances { get; set; }
        = new List<PerformanceRequest>();
}