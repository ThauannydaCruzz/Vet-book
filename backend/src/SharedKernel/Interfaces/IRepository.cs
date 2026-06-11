using VetBook.SharedKernel.Entities;

namespace VetBook.SharedKernel.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<T>> ObterTodosAsync(CancellationToken ct = default);
    Task AdicionarAsync(T entity, CancellationToken ct = default);
    void Atualizar(T entity);
    void Remover(T entity);
}
