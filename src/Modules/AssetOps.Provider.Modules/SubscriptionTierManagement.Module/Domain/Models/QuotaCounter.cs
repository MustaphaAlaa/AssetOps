namespace SubscriptionTierManagement.Domain.Models;

/// <summary>
/// Stores usage counters for time-based quotas.
///
/// Used for features that reset periodically.
///
/// Examples:
/// - API Calls Per Day
/// - Emails Per Month
/// - Exports Per Month
///
/// Unlike TenantUsage, these counters belong to a specific time window.
/// </summary>
public sealed class QuotaCounter
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Tenant that owns the quota.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// Feature being monitored.
    /// </summary>
    public int FeatureId { get; set; }

    /// <summary>
    /// Quota period type.
    /// Examples:
    /// Daily
    /// Monthly
    /// Yearly
    /// </summary>
    public QuotaPeriodType PeriodType { get; set; }

    /// <summary>
    /// Start date of the quota window.
    /// </summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>
    /// End date of the quota window.
    /// </summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>
    /// Current consumed amount within the period.
    /// </summary>
    public long Consumed { get; set; }

    /// <summary>
    /// Cached limit value for fast quota checks.
    ///
    /// Example:
    /// 50,000 API calls/day
    /// </summary>
    public long LimitValue { get; set; }

    /// <summary>
    /// Last successful increment operation.
    /// </summary>
    public DateTime? LastIncrementAt { get; set; }

    // Navigation
    public Feature Feature { get; set; } = default!;
}