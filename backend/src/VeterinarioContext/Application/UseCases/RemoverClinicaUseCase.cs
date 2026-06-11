using VetBook.VeterinarioContext.Application.Interfaces;
using VetBook.VeterinarioContext.Domain.Interfaces;

namespace VetBook.VeterinarioContext.Application.UseCases;

public class RemoverClinicaUseCase
{
    private readonly IClinicaRepository _repo;
    private readonly IVeterinarioUnitOfWork _uow;

    public RemoverClinicaUseCase(IClinicaRepository repo, IVeterinarioUnitOfWork uow)
    {
        _repo = repo; _uow = uow;
    }

    public async Task ExecutarAsync(Guid id, CancellationToken ct)
    {
        var clinica = await _repo.ObterPorIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Clinica {id} nao encontrada.");

        await _repo.RemoverAsync(clinica, ct);
        await _uow.CommitAsync(ct);
    }
}
