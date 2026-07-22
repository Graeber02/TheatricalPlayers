using TheatricalPlayers.Application.DTOs;

namespace TheatricalPlayers.Application.Interfaces;

/// <summary>
/// Serviço responsável pela geração do Statement.
/// </summary>
public interface IStatementService
{
    Task<StatementResponse> GenerateStatementAsync(
        InvoiceRequest invoice);

    Task<string> GenerateXmlAsync(
        InvoiceRequest invoice);
}