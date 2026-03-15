using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectHub.API.Data;
using ProjectHub.API.DTOs;
using ProjectHub.API.Models;

namespace ProjectHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UtilisateursController(AppDbContext db) : ControllerBase
{
    private static UtilisateurDto ToDto(Utilisateur u) => new(
        u.Id, u.Nom, u.Email,
        u.TypeUtilisateur?.Nom, u.TypeUtilisateurId,
        u.Societe?.Nom, u.SocieteId,
        u.Role?.Nom, u.RoleId,
        u.Actif, u.CreatedAt
    );

    [HttpGet]
    public async Task<ActionResult<PagedResult<UtilisateurDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? typeId = null)
    {
        var canManage = User.FindFirst("CanManageUsers")?.Value == "true";
        var isSuperAdmin = User.IsInRole("SuperAdmin");

        if (!canManage && !isSuperAdmin) return Forbid();

        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        var query = db.Utilisateurs.AsNoTracking()
            .Include(u => u.TypeUtilisateur)
            .Include(u => u.Societe)
            .Include(u => u.Role)
            .AsQueryable();

        // Multi-tenant: Admin can only see their own society
        if (currentType == "Admin" && !string.IsNullOrEmpty(currentSocieteId))
            query = query.Where(u => u.SocieteId == currentSocieteId);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(u => u.Nom.Contains(search) || u.Email.Contains(search));

        if (!string.IsNullOrEmpty(typeId))
            query = query.Where(u => u.TypeUtilisateurId == typeId);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => ToDto(u))
            .ToListAsync();

        return Ok(new PagedResult<UtilisateurDto>(items, total, page, pageSize,
            (int)Math.Ceiling((double)total / pageSize)));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UtilisateurDto>> GetById(string id)
    {
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        var user = await db.Utilisateurs.AsNoTracking()
            .Include(u => u.TypeUtilisateur)
            .Include(u => u.Societe)
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user is null) return NotFound();

        // Security Check
        if (currentType == "Admin" && user.SocieteId != currentSocieteId) return Forbid();
        if (currentType is not ("SuperAdmin" or "Admin") && currentUserId != id) return Forbid();

        return Ok(ToDto(user));
    }

    [HttpPost]
    public async Task<ActionResult<UtilisateurDto>> Create([FromBody] CreateUtilisateurRequest req)
    {
        var canManage = User.FindFirst("CanManageUsers")?.Value == "true";
        var isSuperAdmin = User.IsInRole("SuperAdmin");
        
        if (!canManage && !isSuperAdmin) return Forbid();

        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        // Security Check: Admin can only create users for their own society
        if (currentType == "Admin")
        {
            if (req.SocieteId != currentSocieteId)
                return Forbid();
        }

        if (await db.Utilisateurs.AnyAsync(u => u.Email == req.Email))
            return BadRequest(new { message = "Email déjà utilisé." });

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

        user = await db.Utilisateurs
            .Include(u => u.TypeUtilisateur)
            .Include(u => u.Societe)
            .Include(u => u.Role)
            .FirstAsync(u => u.Id == user.Id);

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, ToDto(user));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UtilisateurDto>> Update(string id, [FromBody] UpdateUtilisateurRequest req)
    {
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;

        if (currentType is not ("SuperAdmin" or "Admin") && currentUserId != id)
            return Forbid();

        var user = await db.Utilisateurs
            .Include(u => u.TypeUtilisateur)
            .Include(u => u.Societe)
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user is null) return NotFound();

        user.Nom = req.Nom;
        user.Actif = req.Actif;
        if (currentType is "SuperAdmin" or "Admin")
        {
            if (req.TypeUtilisateurId != null) user.TypeUtilisateurId = req.TypeUtilisateurId;
            if (req.SocieteId != null) user.SocieteId = req.SocieteId;
            if (req.RoleId != null) user.RoleId = req.RoleId;
        }

        await db.SaveChangesAsync();

        // Reload
        await db.Entry(user).Reference(u => u.TypeUtilisateur).LoadAsync();
        await db.Entry(user).Reference(u => u.Role).LoadAsync();
        return Ok(ToDto(user));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var canManage = User.FindFirst("CanManageUsers")?.Value == "true";
        var isSuperAdmin = User.IsInRole("SuperAdmin");

        if (!canManage && !isSuperAdmin) return Forbid();

        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        var user = await db.Utilisateurs.FindAsync(id);
        if (user is null) return NotFound();

        // Admin can only delete from their own society
        if (currentType == "Admin" && user.SocieteId != currentSocieteId) return Forbid();

        user.Actif = false;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("types")]
    public async Task<ActionResult<List<TypeUtilisateur>>> GetTypes()
    {
        return await db.TypesUtilisateurs.ToListAsync();
    }

    [HttpPut("types/{id}")]
    public async Task<IActionResult> UpdateType(string id, [FromBody] TypeUtilisateur req)
    {
        var canManage = User.FindFirst("CanManageRoles")?.Value == "true";
        if (!canManage) return Forbid();

        var type = await db.TypesUtilisateurs.FindAsync(id);
        if (type == null) return NotFound();

        type.CanCreateProject = req.CanCreateProject;
        type.CanCreateTask = req.CanCreateTask;
        type.CanManageUsers = req.CanManageUsers;
        type.CanManageRoles = req.CanManageRoles;
        type.CanApproveConges = req.CanApproveConges;

        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("roles")]
    public async Task<ActionResult<List<Role>>> GetRoles()
    {
        return await db.Roles.ToListAsync();
    }

    [HttpGet("me")]
    public async Task<ActionResult<UtilisateurDto>> Me()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var user = await db.Utilisateurs
            .Include(u => u.TypeUtilisateur)
            .Include(u => u.Societe)
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);
        return user is null ? NotFound() : Ok(ToDto(user));
    }
}
