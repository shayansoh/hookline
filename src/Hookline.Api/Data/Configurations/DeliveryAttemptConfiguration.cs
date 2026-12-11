using Hookline.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hookline.Api.Data.Configurations;

internal sealed class DeliveryAttemptConfiguration : IEntityTypeConfiguration<DeliveryAttempt>
{
    public void Configure(EntityTypeBuilder<DeliveryAttempt> builder)
    {
        builder.ToTable("delivery_attempts", table =>
        {
            table.HasCheckConstraint("ck_delivery_attempts_attempt_number", "attempt_number >= 1");
            table.HasCheckConstraint("ck_delivery_attempts_duration_ms", "duration_ms >= 0");
            table.HasCheckConstraint(
                "ck_delivery_attempts_response_status_code",
                "response_status_code BETWEEN 100 AND 599");
        });

        builder.Property(a => a.Error).HasMaxLength(2000);

        builder.HasIndex(a => new { a.DeliveryId, a.AttemptNumber }).IsUnique();
    }
}