using FashionStore.Domain.Constants;
using FashionStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FashionStore.Infrastructure.Data.Configurations;

public sealed class ActivityConfiguration : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.ToTable("Activities");
        builder.HasKey(activity => activity.Id);
        builder.Property(activity => activity.Id)
            .HasMaxLength(ActivityRules.IdMaximumLength)
            .HasDefaultValueSql("gen_random_uuid()::text");
        builder.Property(activity => activity.UserId).HasMaxLength(ActivityRules.UserIdMaximumLength);
        builder.Property(activity => activity.ActivityType).HasMaxLength(ActivityRules.ActivityTypeMaximumLength).IsRequired();
        builder.Property(activity => activity.EntityType).HasMaxLength(ActivityRules.EntityTypeMaximumLength);
        builder.Property(activity => activity.EntityId).HasMaxLength(ActivityRules.EntityIdMaximumLength);
        builder.Property(activity => activity.Action).HasMaxLength(ActivityRules.ActionMaximumLength).IsRequired();
        builder.Property(activity => activity.Description).HasMaxLength(ActivityRules.DescriptionMaximumLength);
        builder.Property(activity => activity.OldValues).HasColumnType("jsonb");
        builder.Property(activity => activity.NewValues).HasColumnType("jsonb");
        builder.Property(activity => activity.Metadata).HasColumnType("jsonb");
        builder.Property(activity => activity.IpAddress).HasColumnType("inet");
        builder.Property(activity => activity.UserAgent).HasMaxLength(ActivityRules.UserAgentMaximumLength);
        builder.Property(activity => activity.CorrelationId).HasMaxLength(ActivityRules.CorrelationIdMaximumLength);
        builder.Property(activity => activity.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();

        builder.HasOne(activity => activity.User)
            .WithMany()
            .HasForeignKey(activity => activity.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(activity => new { activity.UserId, activity.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("IX_Activities_UserId_CreatedAt");
        builder.HasIndex(activity => new { activity.EntityType, activity.EntityId, activity.CreatedAt })
            .IsDescending(false, false, true)
            .HasDatabaseName("IX_Activities_Entity");
        builder.HasIndex(activity => new { activity.ActivityType, activity.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("IX_Activities_ActivityType_CreatedAt");
        builder.HasIndex(activity => activity.CorrelationId)
            .HasFilter("\"CorrelationId\" IS NOT NULL")
            .HasDatabaseName("IX_Activities_CorrelationId");
    }
}
