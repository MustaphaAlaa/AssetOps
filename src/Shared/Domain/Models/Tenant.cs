namespace AssetOps.Shared.Domain;

public class Tenant
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Subdomain { get; private set; }

    public Guid SubscriptionId { get; private set; }

    public TenantStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

}

public class Asset
{ 
    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string AssetNumber { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public AssetStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private Asset() { }
}
