using SubscriptionTierManagement.Domain.Enums;

namespace SubscriptionTierManagement.Domain.IServices;

public interface IEntitlementService
{
    Task<bool> HasEntitlement(FeatureConstants feature);
}
