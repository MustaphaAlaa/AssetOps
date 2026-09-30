using System.ComponentModel.DataAnnotations;
using SubscriptionTierManagement.Domain.Enums;

namespace SubscriptionTierManagement.Domain.Models;





// public class SubscriptionTier
// {
//     [Key]
//     public Guid Id { get; set; }
//     public required decimal Price { get; set; }
//     public required string Name { get; set; } = default!;
//     public required string Slug { get; set; } = default!;
//     public required bool IsActive { get; set; } = true;
//     public string? Description { get; set; }

//     public DateTime CreatedAt { get; set; }
//     public DateTime UpdatedAt { get; set; }

//     // Navigation
//     public ICollection<TierFeatureValue> FeatureValues { get; set; } = [];
//     public ICollection<TenantSubscription> UserSubscriptions { get; set; } = [];
// }

public class TenantSubscription
{
    [Key]
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid SubscriptionTierId { get; set; }
    public DateTime SubscribedAt { get; set; }
    public DateTime DueDate { get; set; }
}

public class Feature
{
    [Key]
    public Guid Id { get; set; }
    public required string Key { get; set; } = default!;
    public required string DisplayName { get; set; } = default!;
    public string? Description { get; set; }
    public FeatureValueType ValueType { get; set; }
    public string? Unit { get; set; } // Gb, asset, role, etc.
    public string Category { get; set; } = "General";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    // Navigation
    public ICollection<TierFeatureValue> TierValues { get; set; } = [];
}

public class TierFeatureValue
{
    [Key]
    public Guid Id { get; set; }
    public Guid TierId { get; set; }
    public Guid FeatureId { get; set; }
    public decimal? NumericValue { get; set; }
    public bool? BoolValue { get; set; }
    public string? TextValue { get; set; }
    public string? DisplayLabel { get; set; }
    public bool IsEnabled { get; set; } = true;

    public DateTime CreatedAt { get; set; }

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

public class Tier
{
    [Key]
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required bool IsActive { get; set; }
    public required DateTime CreatedAt { get; set; }
}
