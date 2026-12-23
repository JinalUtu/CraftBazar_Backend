
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CraftBazar.Application.AppServices.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using CraftBazar.Application.AppServices.Configurations;
using CraftBazar.Infrastructure.Entities;


namespace CraftBazar.Application.Services;

public sealed class JwtService : IJwtService
{
    private readonly JwtSettings _jwtSettings;

    public JwtService(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;
    }

    public string GenerateToken(User user)
    {
        // Validate user role
        if (user.Role is null)
        {
            throw new InvalidOperationException(
                "User role is not available.");
        }

        // 1. Create user claims
        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(JwtRegisteredClaimNames.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role.Name)
    };

        // 2. Create the security key
        if (string.IsNullOrWhiteSpace(_jwtSettings.Key))
        {
            throw new InvalidOperationException(
                "JWT Key is missing or empty.");
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtSettings.Key));

        // 3. Create signing credentials
        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        // 4. Create JWT token
        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                _jwtSettings.ExpiryMinutes),
            signingCredentials: credentials
        );

        // 5. Convert token object into string
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
