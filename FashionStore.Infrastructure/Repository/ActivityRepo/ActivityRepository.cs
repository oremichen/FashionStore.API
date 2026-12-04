using FashionStore.Domain.Abstractions.Activities;
using FashionStore.Domain.Entities;
using FashionStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FashionStore.Infrastructure.Repository.ActivityRepo;

public sealed class ActivityRepository : IActivityRepository
{
    private readonly FashionStoreDbContext _dbContext;
    private readonly ILogger<ActivityRepository> _logger;

    public ActivityRepository(FashionStoreDbContext dbContext, ILogger<ActivityRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task AddAsync(Activity activity, CancellationToken cancellationToken)
    {
        _logger.LogDebug(
            "Adding activity {ActivityId} of type {ActivityType} for user {UserId}.",
            activity.Id,
            activity.ActivityType,
            activity.UserId);

        await _dbContext.Activities.AddAsync(activity, cancellationToken);

        _logger.LogDebug("Activity {ActivityId} was added to the change tracker.", activity.Id);
    }

    public async Task<Activity?> GetByIdAsync(string id, bool trackChanges, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Retrieving activity {ActivityId}. TrackChanges: {TrackChanges}.", id, trackChanges);

        IQueryable<Activity> query = _dbContext.Activities;
        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        var activity = await query.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (activity is null)
        {
            _logger.LogInformation("Activity {ActivityId} was not found.", id);
        }

        return activity;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        _logger.LogDebug("Saving activity changes.");
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogDebug("Activity changes saved successfully.");
    }
}
