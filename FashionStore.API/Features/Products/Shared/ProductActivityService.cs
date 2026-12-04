using System.Security.Claims;
using System.Text.Json;
using FashionStore.Domain.Abstractions.Activities;
using FashionStore.Domain.Entities;

namespace FashionStore.API.Features.Products.Shared;

public sealed class ProductActivityService(
    IActivityRepository activityRepository,
    IHttpContextAccessor httpContextAccessor,
    ILogger<ProductActivityService> logger) : IProductActivityService
{
    private const string ProductActivityType = "product";
    private const string ProductCreatedAction = "created";
    private const string ProductUpdatedAction = "updated";
    private const string ProductDeletedAction = "deleted";

    public async Task RecordCreatedAsync(Product product, CancellationToken cancellationToken)
    {
        await RecordAsync(product, ProductCreatedAction, null, CreateSnapshot(product), cancellationToken);
    }

    public async Task RecordUpdatedAsync(Product product, JsonDocument oldValues, CancellationToken cancellationToken)
    {
        await RecordAsync(product, ProductUpdatedAction, oldValues, CreateSnapshot(product), cancellationToken);
    }

    public async Task RecordDeletedAsync(Product product, JsonDocument oldValues, CancellationToken cancellationToken)
    {
        await RecordAsync(product, ProductDeletedAction, oldValues, null, cancellationToken);
    }

    public static JsonDocument CreateSnapshot(Product product)
    {
        return JsonSerializer.SerializeToDocument(new
        {
            product.Id,
            product.Name,
            product.Slug,
            product.CategoryId,
            product.BrandId,
            product.TypeId,
            product.OldPrice,
            product.NewPrice,
            product.MinPrice,
            product.MaxPrice,
            product.CurrencyCode,
            product.AvailabilityCount,
            product.IsFeatured,
            product.IsNewArrival,
            product.IsActive,
            product.IsArchived,
            product.PublishedAt
        });
    }

    private async Task RecordAsync(
        Product product,
        string action,
        JsonDocument? oldValues,
        JsonDocument? newValues,
        CancellationToken cancellationToken)
    {
        try
        {
            var context = httpContextAccessor.HttpContext;
            var userId = context?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var activity = Activity.Create(
                ProductActivityType,
                action,
                userId,
                nameof(Product),
                product.Id,
                $"Product '{product.Name}' was {action}.",
                oldValues,
                newValues,
                metadata: null,
                context?.Connection.RemoteIpAddress,
                context?.Request.Headers.UserAgent.ToString(),
                context?.TraceIdentifier);

            logger.LogInformation(
                "Recording product activity {ProductAction} for product {ProductId} by user {UserId}.",
                action,
                product.Id,
                userId);
            await activityRepository.AddAsync(activity, cancellationToken);
            await activityRepository.SaveChangesAsync(cancellationToken);
            logger.LogInformation(
                "Recorded product activity {ActivityId} for product {ProductId}.",
                activity.Id,
                product.Id);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Failed to record product activity {ProductAction} for product {ProductId}.",
                action,
                product.Id);
        }
    }
}
