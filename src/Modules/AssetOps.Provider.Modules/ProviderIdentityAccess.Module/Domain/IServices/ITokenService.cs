
using Shared.Domain.Dtos;
using Shared.Domain.Dtos.Auth;

namespace Shared.Domain.IServices;

public interface ITokenService
{
    Task<string> CreateTokenAsync();
    string GenerateRefreshToken();
    Task<Result<TokenResponse>> RefreshTokenRotation(RefreshRequest request);
     Task<Result<bool>> Logout(string refreshToken);
    
}