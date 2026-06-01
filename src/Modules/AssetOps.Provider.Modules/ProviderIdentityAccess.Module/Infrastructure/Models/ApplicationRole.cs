using Microsoft.AspNetCore.Identity;

namespace ProviderIdentityAccess.Infrastructure.Models;

public class ApplicationRole : IdentityRole<Guid>
{
    public string Description { get; set; } = default!;
}