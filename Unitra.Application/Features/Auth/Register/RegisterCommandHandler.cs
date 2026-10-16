using MediatR;
using Unitra.Application.Abstractions.Identity;
using Unitra.SharedKernel.Results;

namespace Unitra.Application.Features.Auth.Register;

public class RegisterCommandHandler(IIdentityService identityService)
        : IRequestHandler<RegisterCommand, Result<Guid>>
{
    private readonly IIdentityService _identityService = identityService;

    public Task<Result<Guid>> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        return _identityService.CreateUserAsync(
            request.FullName,
            request.Email,
            request.PhoneNumber,
            request.Password,
            request.Role,
            cancellationToken);
    }
}