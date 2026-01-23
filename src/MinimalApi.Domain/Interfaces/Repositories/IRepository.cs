using System.Linq.Expressions;
using MinimalApi.Domain.Entities;

namespace MinimalApi.Domain.Interfaces.Repositories;

public interface IRepository<T> where T : Entity
{
    Task<T?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> BuscarAsync(Expression<Func<T, bool>> predicado, CancellationToken cancellationToken = default);
    Task<T> AdicionarAsync(T entidade, CancellationToken cancellationToken = default);
    void Atualizar(T entidade);
    void Remover(T entidade);
    Task<bool> ExisteAsync(Guid id, CancellationToken cancellationToken = default);
}
