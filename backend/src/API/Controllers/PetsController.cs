using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetBook.CadastroContext.Application.DTOs;
using VetBook.CadastroContext.Application.Interfaces;
using VetBook.CadastroContext.Domain.Interfaces;
using VetBook.SharedKernel.Common;

namespace VetBook.API.Controllers;

[ApiController]
[Route("api/pets")]
[Authorize]
[Produces("application/json")]
[Tags("Pets")]
public class PetsController : ControllerBase
{
    private readonly IPetService _service;

    private readonly ILogger<PetsController> _logger;

    public PetsController(IPetService service, ILogger<PetsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PetResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] PetFiltro filtro, CancellationToken ct)
    {
        var result = await _service.ListarAsync(filtro, ct);
        return Ok(ApiResponse<PagedResult<PetResponse>>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpGet("dono/{donoId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PetResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorDono(Guid donoId, CancellationToken ct)
    {
        var result = await _service.ObterPorDonoAsync(donoId, ct);
        return Ok(ApiResponse<IEnumerable<PetResponse>>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PetResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken ct)
    {
        var result = await _service.ObterPorIdAsync(id, ct);
        return Ok(ApiResponse<PetResponse>.Ok(result, "Operacao realizada com sucesso."));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PetResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CreatePetRequest request, CancellationToken ct)
    {
        var result = await _service.CriarAsync(request, ct);
        _logger.LogInformation("Pet criado: {Id} - {Nome}", result.Id, result.Nome);
        return CreatedAtAction(nameof(ObterPorId), new { id = result.Id },
            ApiResponse<PetResponse>.Ok(result, "Pet cadastrado com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PetResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] UpdatePetRequest request, CancellationToken ct)
    {
        var result = await _service.AtualizarAsync(id, request, ct);
        return Ok(ApiResponse<PetResponse>.Ok(result, "Pet atualizado com sucesso."));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(Guid id, CancellationToken ct)
    {
        await _service.RemoverAsync(id, ct);
        _logger.LogInformation("Pet removido: {Id}", id);
        return NoContent();
    }
}
