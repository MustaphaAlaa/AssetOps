using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProviderIdentityAccess.Domain.IRepository;
using ProviderIdentityAccess.Domain.Models;
using Shared;

namespace ProviderIdentityAccess.Infrastructure.Repositories;

[ServiceRegistration(ServiceLifetime.Scoped, typeof(IRefreshTokenRepository))]
public class RefreshTokenRepository(ProviderIdentityAccessDbContext context) : IRefreshTokenRepository
{
    public async Task AddAsync(RefreshToken token)
    {
        await context.RefreshTokens.AddAsync(token);
    }

    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        var refreshToken = await context.RefreshTokens.AsTracking()
            .FirstOrDefaultAsync(x => x.Token == token);
        return refreshToken;
    }

    public async Task InvalidRefreshTokenAsync(RefreshToken token)
    {
        token.IsRevoked = true;
    }
}