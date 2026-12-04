using FashionStore.API.Features.Delivery.Shared;

namespace FashionStore.API.Features.Delivery.GetPickupMethod;

public interface IGetPickupMethodService
{
    Task<ResponseResult<DeliveryMethodResponse>> ExecuteAsync(CancellationToken cancellationToken);
}
