using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Unitra.Application.Abstractions.Identity;

namespace Unitra.Infrastructure.Identity;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid? UserId
    {
        get
        {
            var value = httpContextAccessor.HttpContext?.User
                .FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(value, out var userId)
                ? userId
                : null;
        }
    }

    public string? Email =>
        httpContextAccessor.HttpContext?.User
            .FindFirstValue(ClaimTypes.Email);
    public string? PhoneNumber =>
        httpContextAccessor.HttpContext?.User
            .FindFirstValue(ClaimTypes.MobilePhone);
    public IReadOnlyList<string> Roles =>
        httpContextAccessor.HttpContext?.User
            .FindAll(ClaimTypes.Role)
            .Select(claim => claim.Value)
            .ToArray() ?? [];

    public bool IsAuthenticated =>
        httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true;
}