namespace SubscriptionTierManagement.Domain.Enums;

/// <summary>
/// Defines how often a quota resets.
/// </summary>
public enum QuotaPeriodType
{
    Daily = 1,
    Weekly = 2,
    Monthly = 3,
    Yearly = 4,
}