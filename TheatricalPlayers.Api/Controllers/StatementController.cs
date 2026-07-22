using Microsoft.AspNetCore.Mvc;
using TheatricalPlayers.Api.Models;
using TheatricalPlayers.Application.DTOs;
using TheatricalPlayers.Application.Interfaces;

namespace TheatricalPlayers.Api.Controllers;

/// <summary>
/// Controller responsável pela geração de Statements.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StatementController : ControllerBase
{
    private readonly IStatementService _service;

    public StatementController(IStatementService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gera um Statement em formato texto.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     POST /api/statement/text
    ///
    /// </remarks>
    /// <param name="request">Dados da fatura.</param>
    /// <returns>Statement em texto.</returns>
    [HttpPost("text")]
    [ProducesResponseType(typeof(StatementResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<StatementResponse>> GenerateText(
        [FromBody] InvoiceRequest request)
    {
        var response = await _service.GenerateStatementAsync(request);

        return Ok(response);
    }

    /// <summary>
    /// Gera um Statement em formato XML.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     POST /api/statement/xml
    ///
    /// </remarks>
    /// <param name="request">Dados da fatura.</param>
    /// <returns>XML gerado.</returns>
    [HttpPost("xml")]
    [Produces("application/xml")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<string>> GenerateXml(
        [FromBody] InvoiceRequest request)
    {
        var xml = await _service.GenerateXmlAsync(request);

        return new ContentResult
        {
            Content = xml,
            ContentType = "application/xml",
            StatusCode = StatusCodes.Status200OK
        };
    }
}