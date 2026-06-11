using VetBook.VeterinarioContext.Application.DTOs;
using VetBook.VeterinarioContext.Application.Interfaces;
using VetBook.VeterinarioContext.Domain.Interfaces;

namespace VetBook.VeterinarioContext.Application.UseCases;

public class AtualizarClinicaUseCase
{
    private readonly IClinicaRepository _repo;
    private readonly IVeterinarioUnitOfWork _uow;

    public AtualizarClinicaUseCase(IClinicaRepository repo, IVeterinarioUnitOfWork uow)
    {
        _repo = repo; _uow = uow;
    }

    public async Task<ClinicaResponse> ExecutarAsync(Guid id, UpdateClinicaRequest request, CancellationToken ct)
    {
        var clinica = await _repo.ObterPorIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Clinica {id} nao encontrada.");

        if (await _repo.NomeExisteAsync(request.Nome, id, ct))
            throw new InvalidOperationException($"Ja existe outra clinica com o nome '{request.Nome}'.");

        clinica.Atualizar(request.Nome, request.Endereco, request.Telefone, request.Email);
        await _uow.CommitAsync(ct);

        return new ClinicaResponse(clinica.Id, clinica.Nome, clinica.Endereco,
            clinica.Telefone, clinica.Email, clinica.Ativo, clinica.DataCadastro);
    }
}
