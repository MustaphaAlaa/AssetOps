namespace ProviderIdentityAccess.Domain.Dtos;

public static class Permissions
{
    public static class Organizations
    {
        public const string Read = "provider.organizations.read";
        public const string Create = "provider.organizations.create";
        public const string Update = "provider.organizations.update";
        public const string Delete = "provider.organizations.delete";
    }

    public static class Subscriptions
    {
        public const string Read = "provider.subscriptions.read";
        public const string Create = "provider.subscriptions.create";
        public const string Update = "provider.subscriptions.update";
        public const string Cancel = "provider.subscriptions.cancel";
    }

    public static class Plans
    {
        public const string Read = "provider.plans.read";
        public const string Create = "provider.plans.create";
        public const string Update = "provider.plans.update";
        public const string Delete = "provider.plans.delete";
    }

    public static class Billing
    {
        public const string Read = "provider.billing.read";
        public const string Manage = "provider.billing.manage";
    }

    public static class Users
    {
        public const string Read = "provider.users.read";
        public const string Create = "provider.users.create";
        public const string Update = "provider.users.update";
        public const string Delete = "provider.users.delete";
    }

    public static class Roles
    {
        public const string Read = "provider.roles.read";
        public const string Create = "provider.roles.create";
        public const string Update = "provider.roles.update";
        public const string Delete = "provider.roles.delete";
    }

    public static class Support
    {
        public const string Access = "provider.support.access";
    }
}