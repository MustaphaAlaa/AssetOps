using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Provider.Shared.Domain.IServices;
using Provider.Shared.Domain.Models;
using ProviderIdentityAccess.Infrastructure.Models;
using Shared;

namespace ProviderIdentityAccess.Infrastructure.Services;

[ServiceRegistration(ServiceLifetime.Scoped, typeof(ICurrentUserService))]
public class CurrentUserService(UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContext)
    : ICurrentUserService
{
    private ApplicationUser? _user = null;
    private UserDto? _userDto = null;
    private string? _email = null;
    private IReadOnlyCollection<string>? _roles;


    private async Task<ApplicationUser?> SetUserAsync()
    {
        if (_user is not null)
            return _user;

        var principal = httpContext.HttpContext?.User;

        if (principal is null)
            throw new UnauthorizedAccessException("No current user context.");

        var user = await userManager.GetUserAsync(principal);

        if (user is null)
            return null;

        _user = user;

        return _user;
    }

    public async Task<Guid> GetUserIdAsync()
    {
        await this.SetUserAsync();
        var userId = _user.Id;
        return userId;
    }

    public async Task<string?> GetEmailAsync()
    {
        if (_email is not null)
            return _email;

        await this.GetUserAsync();

        if (_user is null)
            return null;

        var email = _user.Email;

        _email = email;

        return _email;
    }

    public async Task<UserDto?> GetUserAsync()
    {
        if (_userDto is not null)
            return _userDto;

        await this.SetUserAsync();

        _userDto = new UserDto()
        {
            Id = _user.Id,
            Email = _user!.Email!,
            Username = _user!.UserName!
        };

        return _userDto;
    }

    public async Task<IReadOnlyCollection<string>?> GetRolesAsync()
    {
        if (_user is null)
        {
            var userDto = await this.GetUserAsync();
        }

        if (_roles is not null)
            return _roles;

        _roles = (await userManager.GetRolesAsync(_user)).AsReadOnly();
        return _roles;
    }

    public async Task<bool> IsInRoleAsync(string role)
    {
        if (_roles != null)
            return _roles.Contains(role);

        if (_user is null)
            await this.SetUserAsync();

        _roles = (await userManager.GetRolesAsync(_user)).AsReadOnly();

        return _roles.Contains(role);
    }
}