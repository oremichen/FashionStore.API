using FashionStore.API.Features.Delivery.Shared;
using FashionStore.Domain.Abstractions.Delivery;
using FashionStore.Shared.Constants;

namespace FashionStore.API.Features.Delivery.GetPickupMethod;

public sealed class GetPickupMethodService(
    IDeliveryRepository repository,
    ILogger<GetPickupMethodService> logger) : IGetPickupMethodService
{
    public async Task<ResponseResult<DeliveryMethodResponse>> ExecuteAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Retrieving the active pickup delivery method.");

        var pickupMethod = await repository.GetActivePickupMethodAsync(cancellationToken);
        if (pickupMethod is null)
        {
            logger.LogError("No active pickup delivery method is configured.");
            return new ResponseResult<DeliveryMethodResponse>().Fail(
                "Pickup is unavailable right now.",
                ResponseCodes.UNABLE_TO_LOCATE_RECORD);
        }

        logger.LogInformation("Active pickup delivery method {DeliveryMethodId} was retrieved.", pickupMethod.Id);
        return new ResponseResult<DeliveryMethodResponse>().Success(
            new DeliveryMethodResponse(pickupMethod.Id, pickupMethod.Name, pickupMethod.IsActive),
            "Pickup delivery method retrieved successfully.");
    }
}
