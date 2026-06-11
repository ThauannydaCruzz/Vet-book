using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetBook.SharedKernel.Common;
using VetBook.VeterinarioContext.Application.DTOs;
using VetBook.VeterinarioContext.Application.UseCases;

namespace VetBook.API.Controllers;

[ApiController]
[Route("api/clinicas")]
[Produces("application/json")]
[Tags("Clinicas")]
public class ClinicasController : ControllerBase
{
    private readonly ListarClinicasAtivasUseCase _listarAtivas;
    private readonly ListarClinicasUseCase       _listarTodas;
    private readonly CriarClinicaUseCase         _criar;
    private readonly RemoverClinicaUseCase       _remover;

    public ClinicasController(
        ListarClinicasAtivasUseCase listarAtivas,
        ListarClinicasUseCase       listarTodas,
        CriarClinicaUseCase         criar,
        RemoverClinicaUseCase       remover)
    {
        _listarAtivas = listarAtivas;
        _listarTodas  = listarTodas;
        _criar        = criar;
        _remover      = remover;
    }

    /// <summary>Lista clínicas ativas (público — sem autenticação)</summary>
    [HttpGet("ativas")]
    [AllowAnonymous]
    public async Task<IActionResult> ListarAtivas(CancellationToken ct)
    {
        var clinicas = await _listarAtivas.ExecutarAsync(ct);
        return Ok(ApiResponse<List<ClinicaResponse>>.Ok(clinicas));
    }

    /// <summary>Lista todas as clínicas com paginação (Admin)</summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Listar(
        [FromQuery] int page     = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? busca = null,
        CancellationToken ct = default)
    {
        var result = await _listarTodas.ExecutarAsync(page, pageSize, busca, ct);
        return Ok(ApiResponse<PagedResult<ClinicaResponse>>.Ok(result));
    }

    /// <summary>Cria nova clínica (Admin)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Criar([FromBody] CreateClinicaRequest request, CancellationToken ct)
    {
        var clinica = await _criar.ExecutarAsync(request, ct);
        return CreatedAtAction(nameof(ListarAtivas), ApiResponse<ClinicaResponse>.Ok(clinica, "Clinica criada com sucesso."));
    }

    /// <summary>Remove clínica (Admin)</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Remover(Guid id, CancellationToken ct)
    {
        await _remover.ExecutarAsync(id, ct);
        return Ok(ApiResponse.Ok("Clinica removida com sucesso."));
    }
}
