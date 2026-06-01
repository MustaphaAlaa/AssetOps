using Microsoft.EntityFrameworkCore;
using ProviderIdentityAccess.Domain.Models; 

namespace ProviderIdentityAccess.Infrastructure;

public partial class ProviderIdentityAccessDbContext
{
    public DbSet<RefreshToken> RefreshTokens { get; set; }
}