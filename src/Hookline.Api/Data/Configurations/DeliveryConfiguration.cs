using Hookline.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hookline.Api.Data.Configurations;

internal sealed class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    private const string Pending = nameof(DeliveryStatus.Pending);

    private static readonly string AllowedStatuses = string.Join(
        ", ", Enum.GetNames<DeliveryStatus>().Select(name => $"'{name}'"));

    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.ToTable("deliveries", table =>
        {
            table.HasCheckConstraint("ck_deliveries_status", $"status IN ({AllowedStatuses})");
            table.HasCheckConstraint("ck_deliveries_attempt_count", "attempt_count >= 0");
            table.HasCheckConstraint(
                "ck_deliveries_lifecycle",
                $"(status = '{Pending}' AND next_attempt_at IS NOT NULL AND completed_at IS NULL) OR " +
                $"(status <> '{Pending}' AND next_attempt_at IS NULL AND completed_at IS NOT NULL)");
        });

        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(d => d.CreatedAt).HasDefaultValueSql("now()");

        builder.HasIndex(d => new { d.EventId, d.SubscriberId }).IsUnique();
        builder.HasIndex(d => d.NextAttemptAt).HasFilter($"status = '{Pending}'");

        builder.HasOne(d => d.Event).WithMany()
               .HasForeignKey(d => d.EventId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Subscriber).WithMany()
               .HasForeignKey(d => d.SubscriberId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(d => d.Attempts).WithOne()
               .HasForeignKey(a => a.DeliveryId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}