using ProviderIdentityAccess.Domain.Dtos;
using ProviderIdentityAccess.Domain.Models;

namespace ProviderIdentityAccess.Domain.IRepository;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken token);
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task InvalidRefreshTokenAsync(RefreshToken token);
}