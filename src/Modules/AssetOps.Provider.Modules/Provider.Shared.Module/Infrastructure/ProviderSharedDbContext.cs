using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Provider.Shared.Infrastructure;

public partial class ProviderSharedDbContext(DbContextOptions<ProviderSharedDbContext> options)
    : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>(options)
{
    // private readonly IConfiguration _configuration;

    // _configuration = configuration;


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ProviderSharedDbContext).Assembly);
    }
}