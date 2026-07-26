using Microsoft.AspNetCore.Mvc;
using TheatricalPlayers.Api.Models;
using TheatricalPlayers.Application.DTOs;
using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Application.Services;

namespace TheatricalPlayers.Api.Controllers;

/// <summary>
/// Controller responsável pelo cadastro e consulta de peças (Plays).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PlayController : ControllerBase
{
    private readonly IPlayService _service;

    public PlayController(IPlayService service)
    {
        _service = service;
    }

    /// <summary>
    /// Cadastra uma nova peça no repositório.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     POST /api/play
    ///     {
    ///        "name": "Macbeth",
    ///        "type": "tragedy",
    ///        "lines": 3000
    ///     }
    ///
    /// </remarks>
    /// <param name="request">Dados da peça a ser cadastrada.</param>
    /// <returns>Mensagem de confirmação do cadastro.</returns>
    /// <response code="200">Peça cadastrada com sucesso.</response>
    /// <response code="400">Dados inválidos ou peça já cadastrada.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Add([FromBody] PlayInsert request)
    {
        await _service.AddAsync(request);

        return Ok(new { Message = "Peça cadastrada com sucesso." });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var plays = await _service.listParts();

        return Ok(plays);
    }
}