using Hookline.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hookline.Api.Data.Configurations;

internal sealed class SubscriberConfiguration : IEntityTypeConfiguration<Subscriber>
{
    public void Configure(EntityTypeBuilder<Subscriber> builder)
    {
        builder.ToTable("subscribers", table =>
        {
            table.HasCheckConstraint("ck_subscribers_version", "version >= 1");
        });

        builder.Property(s => s.Name).HasMaxLength(200);
        builder.Property(s => s.Url).HasMaxLength(2048);
        builder.Property(s => s.Secret).HasMaxLength(256);
        builder.Property(s => s.CreatedAt).HasDefaultValueSql("now()");
        builder.Property(s => s.Version).IsConcurrencyToken().HasDefaultValue(1);

        builder.OwnsMany(s => s.Subscriptions, subscription =>
        {
            subscription.ToTable("subscriptions");
            subscription.WithOwner().HasForeignKey("SubscriberId");
            subscription.HasKey("SubscriberId", nameof(Subscription.EventType));
            subscription.Property(s => s.EventType).HasMaxLength(100);
            subscription.Property(s => s.CreatedAt).HasDefaultValueSql("now()");
            subscription.HasIndex(s => s.EventType);
        });
    }
}