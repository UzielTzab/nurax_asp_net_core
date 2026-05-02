using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using apipos.Application.Interfaces;
using apipos.Application.Models;
using apipos.Application.Options;
using apipos.Domain.Entities;
using apipos.Infrastructure.Persistence;
using apipos.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace apipos.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly JwtOptions _jwtOptions;

    public AuthService(AppDbContext db, IOptions<JwtOptions> jwtOptions)
    {
        _db = db;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<AuthResult?> LoginAsync(string email, string password)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
        if (user is null || !user.IsActive)
        {
            return null;
        }

        if (!PasswordHasher.Verify(password, user.PasswordHash))
        {
            return null;
        }

        return await IssueTokensAsync(user);
    }

    public async Task<AuthResult?> RefreshAsync(string refreshToken)
    {
        var tokenHash = TokenHasher.Hash(refreshToken);
        var storedToken = await _db.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

        if (storedToken is null || storedToken.RevokedAt is not null)
        {
            return null;
        }

        if (storedToken.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            return null;
        }

        storedToken.RevokedAt = DateTimeOffset.UtcNow;
        return await IssueTokensAsync(storedToken.User);
    }

    public async Task<bool> LogoutAsync(string refreshToken)
    {
        var tokenHash = TokenHasher.Hash(refreshToken);
        var storedToken = await _db.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
        if (storedToken is null || storedToken.RevokedAt is not null)
        {
            return false;
        }

        storedToken.RevokedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    private async Task<AuthResult> IssueTokensAsync(User user)
    {
        var now = DateTimeOffset.UtcNow;
        var (accessToken, accessTokenExpiresAt) = CreateAccessToken(user, now);
        var refreshToken = TokenGenerator.GenerateRefreshToken();

        var refreshEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = TokenHasher.Hash(refreshToken),
            CreatedAt = now,
            ExpiresAt = now.AddDays(_jwtOptions.RefreshTokenDays)
        };

        _db.RefreshTokens.Add(refreshEntity);
        await _db.SaveChangesAsync();

        return new AuthResult(
            user.Id,
            user.Email,
            accessToken,
            accessTokenExpiresAt,
            refreshToken);
    }

    private (string Token, DateTimeOffset ExpiresAt) CreateAccessToken(User user, DateTimeOffset now)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = now.AddMinutes(_jwtOptions.AccessTokenMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
