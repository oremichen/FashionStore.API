using FashionStore.API.Features.Delivery.Shared;

namespace FashionStore.API.Features.Delivery.GetDeliveryMethods;

public interface IGetDeliveryMethodsService
{
    Task<ResponseResult<IReadOnlyList<DeliveryRateMethodResponse>>> ExecuteAsync(GetDeliveryMethodsRequest request, CancellationToken cancellationToken);
}
