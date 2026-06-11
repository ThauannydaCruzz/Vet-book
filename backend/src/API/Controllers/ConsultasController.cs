using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetBook.AgendamentoContext.Application.DTOs;
using VetBook.AgendamentoContext.Application.Interfaces;
using VetBook.AgendamentoContext.Domain.Interfaces;
using VetBook.SharedKernel.Common;

namespace VetBook.API.Controllers;

[ApiController]
[Route("api/consultas")]
[Authorize]
[Produces("application/json")]
[Tags("Consultas")]
public class ConsultasController : ControllerBase
{
    private readonly IConsultaService _service;

    private readonly ILogger<ConsultasController> _logger;

    public ConsultasController(IConsultaService service, ILogger<ConsultasController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ConsultaResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] ConsultaFiltro filtro, CancellationToken ct)
    {
        var result = await _service.ListarAsync(filtro, ct);
        return Ok(ApiResponse<PagedResult<ConsultaResponse>>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ConsultaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken ct)
    {
        var result = await _service.ObterPorIdAsync(id, ct);
        return Ok(ApiResponse<ConsultaResponse>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpGet("pet/{petId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ConsultaResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorPet(Guid petId, CancellationToken ct)
    {
        var result = await _service.ObterPorPetAsync(petId, ct);
        return Ok(ApiResponse<IEnumerable<ConsultaResponse>>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpGet("veterinario/{veterinarioId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ConsultaResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorVeterinario(Guid veterinarioId, CancellationToken ct)
    {
        var result = await _service.ObterPorVeterinarioAsync(veterinarioId, ct);
        return Ok(ApiResponse<IEnumerable<ConsultaResponse>>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ConsultaResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Agendar([FromBody] CreateConsultaRequest request, CancellationToken ct)
    {
        var result = await _service.AgendarAsync(request, ct);
        _logger.LogInformation("Consulta agendada: {Id}", result.Id);
        return CreatedAtAction(nameof(ObterPorId), new { id = result.Id },
            ApiResponse<ConsultaResponse>.Ok(result, "Consulta agendada com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ConsultaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reagendar(Guid id, [FromBody] UpdateConsultaRequest request, CancellationToken ct)
    {
        var result = await _service.ReagendarAsync(id, request, ct);
        return Ok(ApiResponse<ConsultaResponse>.Ok(result, "Consulta reagendada com sucesso."));
    }

    [HttpPatch("{id:guid}/confirmar")]
    [ProducesResponseType(typeof(ApiResponse<ConsultaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Confirmar(Guid id, CancellationToken ct)
    {
        var result = await _service.ConfirmarAsync(id, ct);
        return Ok(ApiResponse<ConsultaResponse>.Ok(result, "Consulta confirmada com sucesso."));
    }

    [HttpPatch("{id:guid}/cancelar")]
    [ProducesResponseType(typeof(ApiResponse<ConsultaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancelar(Guid id, [FromBody] CancelarConsultaRequest request, CancellationToken ct)
    {
        var result = await _service.CancelarAsync(id, request, ct);
        return Ok(ApiResponse<ConsultaResponse>.Ok(result, "Consulta cancelada."));
    }

    [HttpPatch("{id:guid}/finalizar")]
    [ProducesResponseType(typeof(ApiResponse<ConsultaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Finalizar(Guid id, [FromBody] FinalizarConsultaRequest request, CancellationToken ct)
    {
        var result = await _service.FinalizarAsync(id, request, ct);
        return Ok(ApiResponse<ConsultaResponse>.Ok(result, "Consulta finalizada com sucesso."));
    }
}
