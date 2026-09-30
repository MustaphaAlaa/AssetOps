namespace SubscriptionTierManagement.Domain.Models;

/// <summary>
/// Stores the current usage snapshot for a tenant and feature.
///
/// This table represents the current state only.
/// It is used during quota validation and feature enforcement.
///
/// Examples:
/// - Storage Used = 47.5 GB
/// - Assets Count = 892
/// - Active Users = 18
///
/// Unlike FeatureConsumption, this table does not keep history.
/// Values are updated whenever usage changes.
/// </summary>
public sealed class TenantUsage
{
    public Guid Id { get; set; }

    /// <summary>
    /// Tenant that owns this usage record.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// Feature being tracked.
    /// Example: storage_gb, assets_count, active_users.
    /// </summary>
    public int FeatureId { get; set; }

    /// <summary>
    /// Current consumed amount.
    ///
    /// Examples:
    /// 47.5 = 47.5 GB used
    /// 892 = 892 assets
    /// 18 = 18 users
    /// </summary>
    public decimal CurrentUsage { get; set; }

    /// <summary>
    /// Last time this usage value was recalculated.
    /// Useful for diagnostics and reconciliation jobs.
    /// </summary>
    public DateTime LastCalculatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Feature Feature { get; set; } = default!;
}
