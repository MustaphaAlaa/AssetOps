
namespace SubscriptionTierManagement.Infrastructure;


public class SubscriptionDbContext : DbContext
{
    public DbSet<SubscriptionTier> Tiers { get; set; }
    public DbSet<Feature> Features { get; set; }
    public DbSet<TierFeatureValue> TierFeatureValues { get; set; }
    public DbSet<FeatureTag> FeatureTags { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserSubscription> UserSubscriptions { get; set; }

    public SubscriptionDbContext(DbContextOptions<SubscriptionDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.ApplyConfigurationsFromAssembly(typeof(SubscriptionDbContext).Assembly);
    }

    // Auto-update UpdatedAt on every SaveChanges
    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        foreach (
            var entry in ChangeTracker
                .Entries<BaseEntity>()
                .Where(e => e.State is EntityState.Added or EntityState.Modified)
        )
        {
            entry.Entity.UpdatedAt = DateTime.UtcNow;
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.UtcNow;
        }
        return base.SaveChangesAsync(ct);
    }
}

// SubscriptionTierConfig.cs
public class SubscriptionTierConfig : IEntityTypeConfiguration<SubscriptionTier>
{
    public void Configure(EntityTypeBuilder<SubscriptionTier> b)
    {
        b.ToTable("SubscriptionTiers");
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(50).IsRequired();
        b.Property(x => x.Description).HasMaxLength(500);
        b.HasIndex(x => x.Slug).IsUnique();
        b.HasIndex(x => x.Name).IsUnique();
        b.HasOne(x => x.ParentTier)
            .WithMany(x => x.ChildTiers)
            .HasForeignKey(x => x.ParentTierId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

// TierFeatureValueConfig.cs
public class TierFeatureValueConfig : IEntityTypeConfiguration<TierFeatureValue>
{
    public void Configure(EntityTypeBuilder<TierFeatureValue> b)
    {
        b.ToTable("TierFeatureValues");
        b.Property(x => x.NumericValue).HasColumnType("decimal(18,4)");
        b.Property(x => x.TextValue).HasColumnType("nvarchar(max)");
        b.Property(x => x.DisplayLabel).HasMaxLength(200);

        // Composite unique — one value row per (tier, feature)
        b.HasIndex(x => new { x.TierId, x.FeatureId })
            .IsUnique()
            .HasDatabaseName("UQ_TierFeature");

        // Covering index for the most common lookup
        b.HasIndex(x => new { x.TierId, x.IsEnabled })
            .HasDatabaseName("IX_TFV_TierId_IsEnabled")
            .IncludeProperties(x => new
            {
                x.NumericValue,
                x.BoolValue,
                x.DisplayLabel,
            });

        b.HasOne(x => x.Tier)
            .WithMany(x => x.FeatureValues)
            .HasForeignKey(x => x.TierId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Feature)
            .WithMany(x => x.TierValues)
            .HasForeignKey(x => x.FeatureId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

// FeatureConfig.cs
public class FeatureConfig : IEntityTypeConfiguration<Feature>
{
    public void Configure(EntityTypeBuilder<Feature> b)
    {
        b.ToTable("Features");
        b.Property(x => x.Key).HasMaxLength(100).IsRequired();
        b.Property(x => x.ValueType)
            .HasConversion<string>() // store enum name, not int
            .HasMaxLength(20);
        b.HasIndex(x => x.Key).IsUnique();
        b.HasIndex(x => x.Category).HasDatabaseName("IX_Features_Category");
    }
}
