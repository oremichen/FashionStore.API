namespace FashionStore.API.Features.Delivery.Shared;

public sealed record DeliveryRateResponse(
    string Id, 
    string ZoneId, 
    string ZoneName, 
    string MethodId, 
    string MethodName,
    long PriceKobo, 
    int? EstimatedDaysMin, 
    int? EstimatedDaysMax, 
    bool IsActive);

public sealed record DeliveryRateMethodResponse(
    string DeliveryId, 
    string ZoneId, 
    string ZoneName, 
    string MethodId,
    string MethodName, 
    long PriceKobo, 
    int? EstimatedDaysMin, 
    int? EstimatedDaysMax);

public sealed record DeliveryMethodResponse(
    string Id,
    string Name,
    bool IsActive);

public sealed record DeliveryZoneResponse(
    string Id,
    string Name,
    bool IsDefault,
    bool IsActive);

public sealed record DeliveryMethodCatalogResponse(
    string Id,
    string Name,
    bool IsActive);
