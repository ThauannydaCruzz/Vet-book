using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetBook.SharedKernel.Common;
using VetBook.VeterinarioContext.Application.DTOs;
using VetBook.VeterinarioContext.Application.Interfaces;
using VetBook.VeterinarioContext.Domain.Interfaces;

namespace VetBook.API.Controllers;

[ApiController]
[Route("api/veterinarios")]
[Authorize]
[Produces("application/json")]
[Tags("Veterinarios")]
public class VeterinariosController : ControllerBase
{
    private readonly IVeterinarioService _service;

    private readonly ILogger<VeterinariosController> _logger;

    public VeterinariosController(IVeterinarioService service, ILogger<VeterinariosController> logger)
    {
        _service = service;
        _logger  = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<VeterinarioResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] VeterinarioFiltro filtro, CancellationToken ct)
    {
        var result = await _service.ListarAsync(filtro, ct);
        return Ok(ApiResponse<PagedResult<VeterinarioResponse>>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpGet("ativos")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<VeterinarioResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarAtivos(CancellationToken ct)
    {
        var result = await _service.ListarAtivosAsync(ct);
        return Ok(ApiResponse<IEnumerable<VeterinarioResponse>>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<VeterinarioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken ct)
    {
        var result = await _service.ObterPorIdAsync(id, ct);
        return Ok(ApiResponse<VeterinarioResponse>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Veterinario")]
    [ProducesResponseType(typeof(ApiResponse<VeterinarioResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CreateVeterinarioRequest request, CancellationToken ct)
    {
        var result = await _service.CriarAsync(request, ct);
        _logger.LogInformation("Veterinario criado: {Id} - {Nome}", result.Id, result.Nome);
        return CreatedAtAction(nameof(ObterPorId), new { id = result.Id },
            ApiResponse<VeterinarioResponse>.Ok(result, "Veterinario cadastrado com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Veterinario")]
    [ProducesResponseType(typeof(ApiResponse<VeterinarioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] UpdateVeterinarioRequest request, CancellationToken ct)
    {
        var result = await _service.AtualizarAsync(id, request, ct);
        return Ok(ApiResponse<VeterinarioResponse>.Ok(result, "Veterinario atualizado com sucesso."));
    }

    [HttpPatch("{id:guid}/ativar")]
    [Authorize(Roles = "Admin,Veterinario")]
    [ProducesResponseType(typeof(ApiResponse<VeterinarioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Ativar(Guid id, CancellationToken ct)
    {
        await _service.AtivarAsync(id, ct);
        var result = await _service.ObterPorIdAsync(id, ct);
        return Ok(ApiResponse<VeterinarioResponse>.Ok(result, "Veterinario ativado com sucesso."));
    }

    [HttpPatch("{id:guid}/inativar")]
    [Authorize(Roles = "Admin,Veterinario")]
    [ProducesResponseType(typeof(ApiResponse<VeterinarioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Inativar(Guid id, CancellationToken ct)
    {
        await _service.InativarAsync(id, ct);
        var result = await _service.ObterPorIdAsync(id, ct);
        return Ok(ApiResponse<VeterinarioResponse>.Ok(result, "Veterinario inativado com sucesso."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,Veterinario")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(Guid id, CancellationToken ct)
    {
        await _service.RemoverAsync(id, ct);
        _logger.LogInformation("Veterinario removido: {Id}", id);
        return NoContent();
    }
}
