using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CarAccessoriesAPI.Models;
using Microsoft.IdentityModel.Tokens;

namespace CarAccessoriesAPI.Services;

public class JwtTokenService
{
    private readonly IConfiguration _config;

    public JwtTokenService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateToken(ApplicationUser user)
    {
        var secret = _config["Jwt:Secret"] ?? "AutoGearCarAccessoriesSuperSecureSecretKey2026!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.FullName ?? user.UserName ?? "User"),
            new(ClaimTypes.MobilePhone, user.PhoneNumber ?? ""),
            new(ClaimTypes.Role, user.Role ?? "Staff")
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "CarAccessoriesAPI",
            audience: _config["Jwt:Audience"] ?? "CarAccessoriesApp",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
