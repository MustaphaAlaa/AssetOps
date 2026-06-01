using Provider.Shared.Domain.Models;

namespace Provider.Shared.Domain.IServices;

public interface ICurrentUserService
{
    Task<bool> IsInRoleAsync(string role);
    Task<Guid> GetUserIdAsync();
    Task<UserDto?> GetUserAsync();
    Task<IReadOnlyCollection<string>?> GetRolesAsync();

    Task<string?> GetEmailAsync();
}