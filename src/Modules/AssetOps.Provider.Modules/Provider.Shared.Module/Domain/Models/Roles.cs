namespace Provider.Shared.Domain.Models;

public static class Roles
{
    public const string SuperAdmin = nameof(SuperAdmin);
    public const string SupportAdmin = nameof(SupportAdmin);
    public const string BillingAdmin = nameof(BillingAdmin);

    public static readonly IReadOnlyCollection<string> All =
    [
        SuperAdmin,
        SupportAdmin,
        BillingAdmin
    ];
}