using MediatR;
using Unitra.Application.Abstractions.Identity;
using Unitra.Application.Common;
using Unitra.SharedKernel.Results;

namespace Unitra.Application.Features.Auth.Login;

public class LoginCommandHandler(
    IIdentityService identityService,
    ITokenService tokenService)
        : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly IIdentityService _identityService = identityService;
    private readonly ITokenService _tokenService = tokenService;

    public async Task<Result<AuthResponse>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var userResult = await _identityService.ValidateCredentialsAsync(
            request.Email,
            request.Password,
            cancellationToken);

        if (userResult.IsFailure)
            return Result<AuthResponse>.Failure(userResult.Error!);

        var user = userResult.Value!;

        var roles = await _identityService.GetRolesAsync(
            user.UserId,
            cancellationToken);

        var authResponse = await _tokenService.CreateAuthResponseAsync(
            user.UserId,
            user.FullName,
            user.Email,
            user.PhoneNumber,
            roles,
            cancellationToken);

        return Result<AuthResponse>.Success(authResponse);
    }
}