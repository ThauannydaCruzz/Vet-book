using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetBook.CadastroContext.Application.DTOs;
using VetBook.CadastroContext.Application.Interfaces;
using VetBook.CadastroContext.Domain.Interfaces;
using VetBook.SharedKernel.Common;

namespace VetBook.API.Controllers;

[ApiController]
[Route("api/donos")]
[Authorize]
[Produces("application/json")]
[Tags("Donos")]
public class DonosController : ControllerBase
{
    private readonly IDonoService _service;

    private readonly ILogger<DonosController> _logger;

    public DonosController(IDonoService service, ILogger<DonosController> logger)
    {
        _service = service;
        _logger  = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<DonoResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] DonoFiltro filtro, CancellationToken ct)
    {
        var result = await _service.ListarAsync(filtro, ct);
        return Ok(ApiResponse<PagedResult<DonoResponse>>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<DonoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken ct)
    {
        var result = await _service.ObterPorIdAsync(id, ct);
        return Ok(ApiResponse<DonoResponse>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<DonoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CreateDonoRequest request, CancellationToken ct)
    {
        var result = await _service.CriarAsync(request, ct);
        _logger.LogInformation("Dono criado: {Id} - {Nome}", result.Id, result.Nome);
        return CreatedAtAction(nameof(ObterPorId), new { id = result.Id },
            ApiResponse<DonoResponse>.Ok(result, "Dono cadastrado com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<DonoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] UpdateDonoRequest request, CancellationToken ct)
    {
        var result = await _service.AtualizarAsync(id, request, ct);
        return Ok(ApiResponse<DonoResponse>.Ok(result, "Dono atualizado com sucesso."));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(Guid id, CancellationToken ct)
    {
        await _service.RemoverAsync(id, ct);
        _logger.LogInformation("Dono removido: {Id}", id);
        return NoContent();
    }
}
