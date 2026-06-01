
using System.ComponentModel.DataAnnotations.Schema;

namespace ProviderIdentityAccess.Domain.Models;

public class RefreshToken
{
    public Guid Id { get; set; }

    public string Token { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public bool IsRevoked { get; set; }
    
    
    public Guid UserId { get; set; }
}
 

 
 
 
 