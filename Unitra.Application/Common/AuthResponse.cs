using System;
using System.Collections.Generic;
using System.Text;

namespace Unitra.Application.Common
{

    public sealed record AuthResponse(
        Guid UserId,
        string FullName,
        string Email,
        string PhoneNumber,
        IReadOnlyList<string> Roles,
        string AccessToken,
        DateTime AccessTokenExpiresAtUtc,
        string RefreshToken,
        DateTime RefreshTokenExpiresAtUtc);
}
