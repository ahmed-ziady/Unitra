using MediatR;
using Unitra.SharedKernel.Results;

namespace Unitra.Application.Features.Auth.Register;

public sealed record RegisterCommand(
    string FullName,
    string Email,
    string PhoneNumber,
    string Password,
    string Role
) : IRequest<Result<Guid>>;