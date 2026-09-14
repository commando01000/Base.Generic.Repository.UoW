using Base.Repository;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Repository.Layer.Interfaces
{
    public interface IUnitOfWork<TContext> where TContext : DbContext
    {
        IGenericRepository<TEntity, TKey> Repository<TEntity, TKey>() where TEntity : class;
        Task<int> CompleteAsync(CancellationToken cancellationToken = default);
        Task ExecuteInTransactionAsync(
            Func<CancellationToken, Task> action,
            IsolationLevel? isolation = null,
            CancellationToken cancellationToken = default);
        Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> action,
            IsolationLevel? isolation = null,
            CancellationToken cancellationToken = default);
        Task<IAsyncDisposable?> TryAcquireResourceLockAsync(
            string resourceKey,
            TimeSpan expiry,
            CancellationToken cancellationToken = default);
    }
}
