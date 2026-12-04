using FashionStore.Domain.Entities;

namespace FashionStore.Domain.Abstractions.Activities;

public interface IActivityRepository
{
    Task AddAsync(Activity activity, CancellationToken cancellationToken);
    Task<Activity?> GetByIdAsync(string id, bool trackChanges, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
