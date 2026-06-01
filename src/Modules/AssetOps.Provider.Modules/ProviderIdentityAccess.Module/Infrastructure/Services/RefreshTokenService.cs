using System.Security.Cryptography;
using ProviderIdentityAccess.Domain.Models;
using Shared.Domain.Dtos;
using Shared.Domain.Dtos.Auth;
using Shared.Domain.IServices;

namespace ProviderIdentityAccess.Infrastructure.Services;

public partial class TokenService : ITokenService
{
    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];

        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);

        return Convert.ToBase64String(randomBytes);
    }

    public async Task<Result<TokenResponse>> RefreshTokenRotation(RefreshRequest request)
    {
        var storedToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

        if (storedToken == null)
            return Result<TokenResponse>.Failure("Invalid refresh token");

        if (storedToken.IsRevoked)
            return Result<TokenResponse>.Failure("Token revoked");

        if (storedToken.ExpiresAt < DateTime.UtcNow)
            return Result<TokenResponse>.Failure("Token expired");

        var user = await _userManager.FindByIdAsync(storedToken.UserId.ToString());

        if (user == null)
            return Result<TokenResponse>.Failure("User not found");

        storedToken.IsRevoked = true;

        var newRefreshToken = GenerateRefreshToken();

        var newTokenEntity = new RefreshToken()
        {
            Token = newRefreshToken,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            UserId = storedToken.UserId
        };

        await _refreshTokenRepository.AddAsync(newTokenEntity);
        await _unitOfWork.SaveChangesAsync();

        var accessToken = await CreateTokenAsync();

        var response = new TokenResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken
        };

        return Result<TokenResponse>.Success(response);
    }

    public async Task<Result<bool>> Logout(string refreshToken)
    {
        var storedToken = await _refreshTokenRepository.GetByTokenAsync(refreshToken);

        if (storedToken == null)
            return Result<bool>.Failure("Invalid refresh token");

        if (storedToken.IsRevoked)
            return Result<bool>.Failure("Token already revoked");


        await _refreshTokenRepository.InvalidRefreshTokenAsync(storedToken);

        await _unitOfWork.SaveChangesAsync();
        return Result<bool>.Success(true);
    }
}