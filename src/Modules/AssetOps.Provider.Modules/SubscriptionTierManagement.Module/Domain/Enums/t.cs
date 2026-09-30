using System.ComponentModel.DataAnnotations;

namespace SubscriptionTierManagement.Domain.Enums;

// BaseEntity.cs
// public abstract class BaseEntity
// {
// public Guid Id { get; set; }
// public DateTime CreatedAt { get; set; }
// public DateTime UpdatedAt { get; set; }
// }

// public enum NumericFeatures
// {
//     Assets = 1,
//     Users,
//     Storage,
//     ApiRateLimit,
// }

// public enum BooleanFeatures
// {
//     ApprovalChains,
//     SlaEnforcement,
//     ContractorPortal,
//     DedicatedDatabase,
// }

public enum FeatureValueType
{
    Numeric,
    Boolean,
    Text,
    TextList, // pipe-delimited capability list, "List<string>|string"
}

// SubscriptionTier.cs
public class SubscriptionTier
{
    [Key]
    public Guid SubscriptionTierId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string? Description { get; set; }
    public int MonthlyPriceCents { get; set; }

    public bool IsActive { get; set; } = true;

    // public int? ParentTierId { get; set; }

    // Navigation
    public SubscriptionTier? ParentTier { get; set; }
    public ICollection<SubscriptionTier> ChildTiers { get; set; } = [];
    public ICollection<TierFeatureValue> FeatureValues { get; set; } = [];
    public ICollection<TenantSubscription> UserSubscriptions { get; set; } = [];
}

public class Feature
{
    [Key]
    public Guid FeatureId { get; set; }
    public string Key { get; set; } = default!;
    public string DisplayName { get; set; } = default!;
    public string? Description { get; set; }
    public FeatureValueType ValueType { get; set; }
    public string? Unit { get; set; } // Gb, asset, role, etc.
    public string Category { get; set; } = "General";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public ICollection<TierFeatureValue> TierValues { get; set; } = [];
}

public class TierFeatureValue
{
    [Key]
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid TierId { get; set; }
    public Guid FeatureId { get; set; }
    public decimal? NumericValue { get; set; }
    public bool? BoolValue { get; set; }
    public string? TextValue { get; set; }
    public string? DisplayLabel { get; set; }
    public bool IsEnabled { get; set; } = true;

    // Navigation
    public SubscriptionTier Tier { get; set; } = default!;
    public Feature Feature { get; set; } = default!;

    // Domain helper — resolves display string without ORM involvement
    public string ResolveDisplayValue() =>
        DisplayLabel
        ?? Feature.ValueType switch
        {
            FeatureValueType.Numeric => NumericValue == -1
                ? "Unlimited"
                : $"{NumericValue:N0} {Feature.Unit}".Trim(),
            FeatureValueType.Boolean => BoolValue == true ? "Included" : "Not included",
            FeatureValueType.Text => TextValue ?? string.Empty,
            FeatureValueType.TextList => TextValue?.Replace("|", " + ") ?? string.Empty,
            _ => string.Empty,
        };
}

