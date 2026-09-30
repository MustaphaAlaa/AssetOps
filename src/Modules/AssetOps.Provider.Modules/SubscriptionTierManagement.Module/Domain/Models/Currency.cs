namespace SubscriptionTierManagement.Domain.Modelaaa;

public class Currency
{
    public Guid Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required string Symbol { get; set; }
}