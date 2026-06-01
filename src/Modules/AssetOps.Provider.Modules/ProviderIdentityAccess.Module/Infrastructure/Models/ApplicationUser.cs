using Microsoft.AspNetCore.Identity;
using ProviderIdentityAccess.Domain.Models;

namespace ProviderIdentityAccess.Infrastructure.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}