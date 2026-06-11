using VetBook.CadastroContext.Application.Interfaces;
using VetBook.CadastroContext.Domain.Interfaces;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.CadastroContext.Application.UseCases.Pets;

public class RemoverPetUseCase
{
    private readonly IPetRepository _repository;
    private readonly ICadastroUnitOfWork _unitOfWork;

    public RemoverPetUseCase(IPetRepository repository, ICadastroUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        var pet = await _repository.ObterPorIdAsync(id, ct)
            ?? throw new NotFoundException("Pet", id);

        var possuiConsultas = await _repository.PossuiConsultasFuturasAsync(id, ct);
        if (possuiConsultas)
            throw new DomainException("Nao e possivel remover um pet com consultas futuras agendadas.");

        _repository.Remover(pet);
        await _unitOfWork.CommitAsync(ct);
    }
}
