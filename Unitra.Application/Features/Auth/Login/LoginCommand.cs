using MediatR;
using Unitra.Application.Abstractions.Identity;
using Unitra.Application.Common;
using Unitra.SharedKernel.Results;

namespace Unitra.Application.Features.Auth.Login;

public sealed record LoginCommand(
    string Email,
    string Password
) : IRequest<Result<AuthResponse>>;