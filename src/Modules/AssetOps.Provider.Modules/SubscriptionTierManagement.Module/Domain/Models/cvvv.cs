using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SubscriptionTierManagement.Domain.Modelaaa;

public class SubscriptionTier
{
    [Key]
    public Guid Id { get; set; }
    public required string Key { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public required bool IsActive { get; set; }
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public ICollection<TierFeatureValue> FeatureValues { get; set; }
    public ICollection<TenantSubscriptionTier> TenantSubscriptionTier { get; set; }
}

public class Feature
{
    [Key]
    public Guid Id { get; set; }
}

public class TierFeatureValue
{
    [Key]
    public Guid Id { get; set; }

    [ForeignKey("Feature")]
    public Guid FeatureId { get; set; }
    public Feature Feature { get; set; }
}

public class TenantSubscriptionTier
{
    [Key]
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid SubscriptionTierId { get; set; }
}

public class TierPrice { }

public class Tier
{
    [Key]
    public Guid TierId { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required bool IsActive { get; set; }
    public required decimal Price { get; set; }
    public required DateTime CreatedAt { get; set; }
}
