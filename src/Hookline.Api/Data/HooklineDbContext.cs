using Hookline.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Hookline.Api.Data;

public sealed class HooklineDbContext(DbContextOptions<HooklineDbContext> options)
    : DbContext(options)
{
    public DbSet<Subscriber> Subscribers => Set<Subscriber>();
    public DbSet<WebhookEvent> Events => Set<WebhookEvent>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<DeliveryAttempt> DeliveryAttempts => Set<DeliveryAttempt>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HooklineDbContext).Assembly);
}