using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Outlier.Application.Common.Configurations;
using Microsoft.IdentityModel.Tokens;

namespace Outlier.Application.Common.Extensions;

public class TokenGenerator
{
    private readonly JwtConfiguration jwtConfiguration;

    public TokenGenerator(JwtConfiguration jwtConfiguration)
    {
        this.jwtConfiguration = jwtConfiguration;
    }

    public string GenerateAccessToken(Guid id)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this.jwtConfiguration.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.Now.AddDays(Convert.ToDouble(this.jwtConfiguration.ExpireDays));

        var token = new JwtSecurityToken(
            this.jwtConfiguration.Issuer,
            this.jwtConfiguration.Audience,
            claims,
            expires: expires,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);

        return Convert.ToBase64String(randomNumber);
    }

    public (DateTimeOffset ExpireAt, int ExpireMinutes) GenerateExpire()
    {
        var now = DateTimeOffset.UtcNow;

        var expireAt = now.AddDays(this.jwtConfiguration.ExpireDays);

        return (expireAt, this.jwtConfiguration.ExpireDays * 24 * 60 * 60);
    }
}