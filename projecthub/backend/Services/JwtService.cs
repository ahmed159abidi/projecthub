using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using ProjectHub.API.Models;

namespace ProjectHub.API.Services;

public interface IJwtService
{
    string GenerateToken(Utilisateur user);
    ClaimsPrincipal? ValidateToken(string token);
}

public class JwtService(IConfiguration config) : IJwtService
{
    public string GenerateToken(Utilisateur user)
    {
        var settings = config.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings["SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(int.Parse(settings["ExpirationMinutes"]!));

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.Nom),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.TypeUtilisateur?.Nom ?? "User"),
            new Claim("RoleId", user.RoleId ?? ""),
            new Claim("SocieteId", user.SocieteId ?? ""),
            new Claim("TypeUtilisateur", user.TypeUtilisateur?.Nom ?? ""),
            new Claim("CanCreateProject", (user.TypeUtilisateur?.CanCreateProject ?? false).ToString().ToLower()),
            new Claim("CanCreateTask", (user.TypeUtilisateur?.CanCreateTask ?? false).ToString().ToLower()),
            new Claim("CanManageUsers", (user.TypeUtilisateur?.CanManageUsers ?? false).ToString().ToLower()),
            new Claim("CanManageRoles", (user.TypeUtilisateur?.CanManageRoles ?? false).ToString().ToLower()),
            new Claim("CanApproveConges", (user.TypeUtilisateur?.CanApproveConges ?? false).ToString().ToLower())
        };

        var token = new JwtSecurityToken(
            issuer: settings["Issuer"],
            audience: settings["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        var settings = config.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings["SecretKey"]!));

        try
        {
            var handler = new JwtSecurityTokenHandler();
            return handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = true,
                ValidIssuer = settings["Issuer"],
                ValidateAudience = true,
                ValidAudience = settings["Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);
        }
        catch { return null; }
    }
}
