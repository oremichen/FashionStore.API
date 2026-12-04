using System.Text.Json;
using FashionStore.Domain.Entities;

namespace FashionStore.API.Features.Products.Shared;

public interface IProductActivityService
{
    Task RecordCreatedAsync(Product product, CancellationToken cancellationToken);
    Task RecordUpdatedAsync(Product product, JsonDocument oldValues, CancellationToken cancellationToken);
    Task RecordDeletedAsync(Product product, JsonDocument oldValues, CancellationToken cancellationToken);
}
