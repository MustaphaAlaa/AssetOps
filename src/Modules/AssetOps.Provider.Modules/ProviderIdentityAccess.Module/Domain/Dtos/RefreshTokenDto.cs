namespace ProviderIdentityAccess.Domain.Dtos;

public class RefreshTokenDto
{
    public Guid Id { get; set; }

    public string Token { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public bool IsRevoked { get; set; }

    public Guid UserId { get; set; }
}