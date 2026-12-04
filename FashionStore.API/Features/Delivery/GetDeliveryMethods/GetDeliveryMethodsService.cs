using FashionStore.API.Features.Delivery.Shared;
using FashionStore.Domain.Abstractions.Delivery;
using FashionStore.Shared.Constants;

namespace FashionStore.API.Features.Delivery.GetDeliveryMethods;

public sealed class GetDeliveryMethodsService(IDeliveryRepository repository) : IGetDeliveryMethodsService
{
    public async Task<ResponseResult<IReadOnlyList<DeliveryRateMethodResponse>>> ExecuteAsync(GetDeliveryMethodsRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.State))
        {
            return new ResponseResult<IReadOnlyList<DeliveryRateMethodResponse>>().Fail("State is required.", ResponseCodes.INVALID_ACTION);
        }
        
        var rates = await repository.GetActiveRatesForStateAsync(request.State.Trim(), cancellationToken);
        
        var result = new List<DeliveryRateMethodResponse>();
       
        foreach (var rate in rates)
        {
            result.Add(new DeliveryRateMethodResponse(
                rate.Id, 
                rate.Zone.Id, 
                rate.Zone.Name, 
                rate.Method.Id, 
                rate.Method.Name, 
                request.IncludeRates is false ? 0 : rate.PriceKobo,
                rate.EstimatedDaysMin, 
                rate.EstimatedDaysMax));
        }
        
        return new ResponseResult<IReadOnlyList<DeliveryRateMethodResponse>>().Success(result, "Delivery methods retrieved successfully.");
    }
}
