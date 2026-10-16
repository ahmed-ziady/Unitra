using Unitra.Application.Common;

namespace Unitra.Application.Abstractions.Identity
{
    public interface ITokenService
    {
        Task<AuthResponse> CreateAuthResponseAsync(
            Guid userId,
            string fullName,
            string email,
            string phoneNumber,
            IReadOnlyList<string> roles,
            CancellationToken cancellationToken);

        string HashRefreshToken(string refreshToken);
    }
}
