using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProviderIdentityAccess.Domain.Models;
using ProviderIdentityAccess.Infrastructure.Models;

namespace ProviderIdentityAccess.Infrastructure;

public partial class ProviderIdentityAccessDbContext(DbContextOptions<ProviderIdentityAccessDbContext> options)
    : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ProviderIdentityAccessDbContext).Assembly);

       

        builder.Entity<RefreshToken>().HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId);
 
    }
}