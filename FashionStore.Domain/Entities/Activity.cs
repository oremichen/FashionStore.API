using System.Net;
using System.Text.Json;
using FashionStore.Domain.Constants;

namespace FashionStore.Domain.Entities;

public sealed class Activity
{
    private Activity()
    {
    }

    public string Id { get; private set; } = null!;
    public string? UserId { get; private set; }
    public string ActivityType { get; private set; } = null!;
    public string? EntityType { get; private set; }
    public string? EntityId { get; private set; }
    public string Action { get; private set; } = null!;
    public string? Description { get; private set; }
    public JsonDocument? OldValues { get; private set; }
    public JsonDocument? NewValues { get; private set; }
    public JsonDocument? Metadata { get; private set; }
    public IPAddress? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public string? CorrelationId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public ApplicationUser? User { get; private set; }

    public static Activity Create(
        string activityType,
        string action,
        string? userId = null,
        string? entityType = null,
        string? entityId = null,
        string? description = null,
        JsonDocument? oldValues = null,
        JsonDocument? newValues = null,
        JsonDocument? metadata = null,
        IPAddress? ipAddress = null,
        string? userAgent = null,
        string? correlationId = null)
    {
        return new Activity
        {
            Id = Guid.NewGuid().ToString(),
            UserId = NormalizeOptionalValue(userId, ActivityRules.UserIdMaximumLength, nameof(userId)),
            ActivityType = RequireValue(activityType, ActivityRules.ActivityTypeMaximumLength, nameof(activityType)),
            EntityType = NormalizeOptionalValue(entityType, ActivityRules.EntityTypeMaximumLength, nameof(entityType)),
            EntityId = NormalizeOptionalValue(entityId, ActivityRules.EntityIdMaximumLength, nameof(entityId)),
            Action = RequireValue(action, ActivityRules.ActionMaximumLength, nameof(action)),
            Description = NormalizeOptionalValue(description, ActivityRules.DescriptionMaximumLength, nameof(description)),
            OldValues = oldValues,
            NewValues = newValues,
            Metadata = metadata,
            IpAddress = ipAddress,
            UserAgent = NormalizeOptionalValue(userAgent, ActivityRules.UserAgentMaximumLength, nameof(userAgent)),
            CorrelationId = NormalizeOptionalValue(correlationId, ActivityRules.CorrelationIdMaximumLength, nameof(correlationId)),
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    private static string RequireValue(string? value, int maximumLength, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("A value is required.", parameterName);
        }

        var normalizedValue = value.Trim();
        if (normalizedValue.Length > maximumLength)
        {
            throw new ArgumentException($"The value cannot exceed {maximumLength} characters.", parameterName);
        }

        return normalizedValue;
    }

    private static string? NormalizeOptionalValue(string? value, int maximumLength, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return RequireValue(value, maximumLength, parameterName);
    }
}
