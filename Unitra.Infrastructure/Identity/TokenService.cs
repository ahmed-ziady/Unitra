using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Unitra.Application.Abstractions.Identity;
using Unitra.Application.Common;
using Unitra.Infrastructure.Identity.Options;
using Unitra.Infrastructure.Persistence;

namespace Unitra.Infrastructure.Identity;

public class TokenService(
    IOptions<JwtOptions> jwtOptions,
    UnitraDbContext dbContext) : ITokenService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;
    private readonly UnitraDbContext _dbContext = dbContext;

    public async Task<AuthResponse> CreateAuthResponseAsync(
        Guid userId,
        string fullName,
        string email,
        string phoneNumber,
        IReadOnlyList<string> roles,
        CancellationToken cancellationToken)
    {
        var accessTokenExpiresAtUtc = DateTime.UtcNow
            .AddMinutes(_jwtOptions.AccessTokenExpirationMinutes);

        var refreshTokenExpiresAtUtc = DateTime.UtcNow
            .AddDays(_jwtOptions.RefreshTokenExpirationDays);

        var accessToken = CreateAccessToken(
            userId,
            fullName,
            email,

            roles,
            accessTokenExpiresAtUtc);

        var refreshToken = CreateRefreshToken();

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = HashRefreshToken(refreshToken),
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = refreshTokenExpiresAtUtc
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            userId,
            fullName,
            email,
            phoneNumber,
            roles,
            accessToken,
            accessTokenExpiresAtUtc,
            refreshToken,
            refreshTokenExpiresAtUtc);
    }

    public string HashRefreshToken(string refreshToken)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));
        return Convert.ToBase64String(bytes);
    }

    private string CreateAccessToken(
        Guid userId,
        string fullName,
        string email,
        IReadOnlyList<string> roles,
        DateTime expiresAtUtc)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.Email, email),
            new("full_name", fullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string CreateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }
}