using AutoMapper;
using VetBook.VeterinarioContext.Application.DTOs;
using VetBook.VeterinarioContext.Domain.Interfaces;

namespace VetBook.VeterinarioContext.Application.UseCases;

public class ListarClinicasAtivasUseCase
{
    private readonly IClinicaRepository _repo;
    private readonly IMapper _mapper;

    public ListarClinicasAtivasUseCase(IClinicaRepository repo, IMapper mapper)
    {
        _repo = repo; _mapper = mapper;
    }

    public async Task<List<ClinicaResponse>> ExecutarAsync(CancellationToken ct)
    {
        var clinicas = await _repo.ListarAtivasAsync(ct);
        return clinicas.Select(c => _mapper.Map<ClinicaResponse>(c)).ToList();
    }
}
