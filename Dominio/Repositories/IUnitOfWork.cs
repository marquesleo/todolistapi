namespace Dominio.Repositories;

public interface IUnitOfWork : IAsyncDisposable
{
    Task BeginTransaction(CancellationToken cancellationToken = default);
    Task Commit(CancellationToken cancellationToken = default);
    Task Rollback(CancellationToken cancellationToken = default);
}