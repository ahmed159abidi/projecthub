using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectHub.API.Data;
using ProjectHub.API.DTOs;
using ProjectHub.API.Models;
using ProjectHub.API.Services;

namespace ProjectHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, IJwtService jwt, IConfiguration config) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req)
    {
        var user = await db.Utilisateurs
            .Include(u => u.TypeUtilisateur)
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == req.Email && u.Actif);

        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.MotDePasse))
            return Unauthorized(new { message = "Email ou mot de passe incorrect." });

        var token = jwt.GenerateToken(user);
        var expires = DateTime.UtcNow.AddMinutes(
            int.Parse(config["JwtSettings:ExpirationMinutes"]!));

        return Ok(new LoginResponse(
            token,
            user.Id,
            user.Nom,
            user.Email,
            user.Role?.Nom ?? "",
            user.TypeUtilisateur?.Nom ?? "",
            user.SocieteId,
            expires
        ));
    }

    [HttpPost("register")]
    public async Task<ActionResult<LoginResponse>> Register([FromBody] RegisterRequest req)
    {
        if (await db.Utilisateurs.AnyAsync(u => u.Email == req.Email))
            return BadRequest(new { message = "Cet email est déjà utilisé." });

        var type = await db.TypesUtilisateurs.FindAsync(req.TypeUtilisateurId);
        if (type is null) return BadRequest(new { message = "Type utilisateur invalide." });

        var user = new Utilisateur
        {
            Nom = req.Nom,
            Email = req.Email,
            MotDePasse = BCrypt.Net.BCrypt.HashPassword(req.Password),
            TypeUtilisateurId = req.TypeUtilisateurId,
            SocieteId = req.SocieteId,
            RoleId = req.RoleId
        };

        db.Utilisateurs.Add(user);
        await db.SaveChangesAsync();

        // Reload with includes
        user = await db.Utilisateurs
            .Include(u => u.TypeUtilisateur)
            .Include(u => u.Role)
            .FirstAsync(u => u.Id == user.Id);

        var token = jwt.GenerateToken(user);
        var expires = DateTime.UtcNow.AddMinutes(
            int.Parse(config["JwtSettings:ExpirationMinutes"]!));

        return Ok(new LoginResponse(
            token, user.Id, user.Nom, user.Email,
            user.Role?.Nom ?? "", user.TypeUtilisateur?.Nom ?? "", user.SocieteId, expires
        ));
    }

    [HttpPost("change-password")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var user = await db.Utilisateurs.FindAsync(userId);
        if (user is null) return NotFound();

        if (!BCrypt.Net.BCrypt.Verify(req.OldPassword, user.MotDePasse))
            return BadRequest(new { message = "Ancien mot de passe incorrect." });

        user.MotDePasse = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        await db.SaveChangesAsync();
        return Ok(new { message = "Mot de passe modifié avec succès." });
    }
}

public record ChangePasswordRequest(string OldPassword, string NewPassword);
