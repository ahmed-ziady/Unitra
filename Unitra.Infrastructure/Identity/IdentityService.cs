using Microsoft.AspNetCore.Identity;
using Unitra.Application.Abstractions.Identity;
using Unitra.Application.Common.Security;
using Unitra.SharedKernel.Results;
using static Unitra.Application.Abstractions.Identity.IIdentityService;

namespace Unitra.Infrastructure.Identity;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager) : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

    public async Task<Result<Guid>> CreateUserAsync(
        string fullName,
        string email,
        string phoneNumber,
        string password,
        string role,
        CancellationToken cancellationToken)
    {
        if (!UnitraRoles.All.Contains(role))
            return Result<Guid>.Failure(new Error("Role.Invalid", "Invalid role."));

        var existingUser = await _userManager.FindByEmailAsync(email);

        if (existingUser is not null)
            return Result<Guid>.Failure(new Error("User.EmailExists", "Email is already registered."));

        if (!await _roleManager.RoleExistsAsync(role))
            await _roleManager.CreateAsync(new ApplicationRole { Name = role });

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FullName = fullName.Trim(),
            Email = email.Trim(),
            PhoneNumber = phoneNumber.Trim(),
            UserName = email.Trim(),
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            var message = string.Join(", ", result.Errors.Select(x => x.Description));
            return Result<Guid>.Failure(new Error("User.CreateFailed", message));
        }

        var roleResult = await _userManager.AddToRoleAsync(user, role);

        if (!roleResult.Succeeded)
        {
            var message = string.Join(", ", roleResult.Errors.Select(x => x.Description));
            return Result<Guid>.Failure(new Error("User.RoleFailed", message));
        }

        return Result<Guid>.Success(user.Id);
    }

    public async Task<Result<ApplicationUserInfo>> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null || !user.IsActive)
            return Result<ApplicationUserInfo>.Failure(new Error("Auth.InvalidCredentials", "Invalid email or password."));

        var isValidPassword = await _userManager.CheckPasswordAsync(user, password);

        if (!isValidPassword)
            return Result<ApplicationUserInfo>.Failure(new Error("Auth.InvalidCredentials", "Invalid email or password."));

        return Result<ApplicationUserInfo>.Success(
            new ApplicationUserInfo(user.Id, user.FullName, user.Email!,user.PhoneNumber!));
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return [];

        var roles = await _userManager.GetRolesAsync(user);
        return [.. roles];
    }

   
}