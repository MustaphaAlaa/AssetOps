

using Shared.Domain.Dtos.Auth;

namespace Provider.Shared.Application.Dtos.Auth;

public class AuthResponse : TokenResponse
{
    public string Email { get; set; }
    public string UserName { get; set; }
}