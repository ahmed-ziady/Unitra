using System;
using System.Collections.Generic;
using System.Text;
using Unitra.SharedKernel.Results;

namespace Unitra.Application.Abstractions.Identity
{
    public interface IIdentityService
    {
        Task<Result<Guid>> CreateUserAsync(
      string fullName,
      string email,
      string phoneNumber,
      string password,
      string role,

      CancellationToken cancellationToken);
        Task<Result<ApplicationUserInfo>> ValidateCredentialsAsync(
      string email,
      string password,
      CancellationToken cancellationToken);

        Task<IReadOnlyList<string>> GetRolesAsync(
            Guid userId,
            CancellationToken cancellationToken);
    

    public sealed record ApplicationUserInfo(
        Guid UserId,
        string FullName,
        string Email,
        string PhoneNumber);

    }
}
