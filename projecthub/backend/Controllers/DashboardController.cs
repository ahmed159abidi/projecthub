using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectHub.API.Data;
using ProjectHub.API.DTOs;
using ProjectHub.API.Models;

namespace ProjectHub.API.Controllers;

// ═══════════════════════════════════════════════════════════════════════════
//  DASHBOARD
// ═══════════════════════════════════════════════════════════════════════════
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController(AppDbContext db) : ControllerBase
{
    [HttpGet("admin")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<ActionResult<DashboardStats>> GetAdminStats()
    {
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        var projectsQuery = db.Projets.AsNoTracking();
        var tasksQuery = db.Taches.AsNoTracking();
        var usersQuery = db.Utilisateurs.AsNoTracking();
        var pointsQuery = db.Pointages.AsNoTracking();

        // Multi-tenant filtering
        if (currentType == "Admin" && !string.IsNullOrEmpty(currentSocieteId))
        {
            projectsQuery = projectsQuery.Where(p => p.ChefProjet!.SocieteId == currentSocieteId);
            tasksQuery = tasksQuery.Where(t => t.Projet!.ChefProjet!.SocieteId == currentSocieteId);
            usersQuery = usersQuery.Where(u => u.SocieteId == currentSocieteId);
            pointsQuery = pointsQuery.Where(p => p.Utilisateur!.SocieteId == currentSocieteId);
        }

        var totalProjets = await projectsQuery.CountAsync();
        var projetsActifs = await projectsQuery.CountAsync(p => p.Status == "Actif" && p.Actif);
        var totalTaches = await tasksQuery.CountAsync();
        var tachesEnCours = await tasksQuery.CountAsync(t => t.Statut == "EnCours" && t.Actif);
        var totalUsers = await usersQuery.CountAsync();
        var usersActifs = await usersQuery.CountAsync(u => u.Actif);
        var heures = await pointsQuery.SumAsync(p => (double?)p.Duree) ?? 0;

        var recentProjets = await projectsQuery
            .Include(p => p.ChefProjet).Include(p => p.Taches).Include(p => p.Membres)
            .OrderByDescending(p => p.CreatedAt)
            .Take(5)
            .Select(p => new ProjetDto(p.Id, p.Nom, p.Description, p.StartDate, p.FinDate,
                p.Status, p.Priorite, p.ChefProjet!.Nom, p.UtilisateurId,
                p.Taches.Count, p.Membres.Count, p.Actif, p.CreatedAt))
            .ToListAsync();

        var tachesPrio = await tasksQuery
            .Include(t => t.Projet)
            .Include(t => t.Assignations).ThenInclude(a => a.Utilisateur)
            .Where(t => t.Priorite == "Haute" && t.Actif && t.Statut != "Termine")
            .Take(5)
            .Select(t => new TacheDto(t.Id, t.ProjetId, t.Projet!.Nom, t.Titre,
                t.Description, t.Statut, t.Priorite, t.DateLimite,
                t.TempsEstime, t.TempsReel, t.DevComment, t.TestComment, t.Actif, t.CreatedAt,
                t.Assignations.Select(a => a.Utilisateur!.Nom).ToList(),
                t.Assignations.Select(a => a.UtilisateurId).ToList()))
            .ToListAsync();

        return Ok(new DashboardStats(
            totalProjets, projetsActifs, totalTaches, tachesEnCours,
            totalUsers, usersActifs, heures, recentProjets, tachesPrio
        ));
    }

    [HttpGet("user")]
    public async Task<ActionResult<object>> GetUserStats()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        var stats = await db.Utilisateurs.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new {
                mesProjets = db.Projets.AsNoTracking().Count(p => p.UtilisateurId == userId || p.Membres.Any(m => m.UtilisateurId == userId)),
                mesTaches = db.Taches.AsNoTracking().Count(t => t.Assignations.Any(a => a.UtilisateurId == userId) && t.Actif),
                tachesTerminees = db.Taches.AsNoTracking().Count(t => t.Assignations.Any(a => a.UtilisateurId == userId) && t.Statut == "Termine"),
                heures = db.Pointages.AsNoTracking().Where(p => p.UtilisateurId == userId).Sum(p => (double?)p.Duree) ?? 0
            })
            .FirstOrDefaultAsync();

        return Ok(stats ?? (object)new { mesProjets = 0, mesTaches = 0, tachesTerminees = 0, heures = 0.0 });
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  ROLES
// ═══════════════════════════════════════════════════════════════════════════
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class RolesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<RoleDto>>> GetAll()
    {
        var roles = await db.Roles
            .Include(r => r.Permissions)
            .Select(r => new RoleDto(r.Id, r.Nom, r.Actif, r.Permissions.Count))
            .ToListAsync();
        return Ok(roles);
    }

    [HttpPost]
    public async Task<ActionResult<RoleDto>> Create([FromBody] CreateRoleRequest req)
    {
        var role = new Role { Nom = req.Nom };
        db.Roles.Add(role);
        await db.SaveChangesAsync();
        return Ok(new RoleDto(role.Id, role.Nom, role.Actif, 0));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var role = await db.Roles.FindAsync(id);
        if (role is null) return NotFound();
        role.Actif = false;
        await db.SaveChangesAsync();
        return NoContent();
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  TYPES UTILISATEURS
// ═══════════════════════════════════════════════════════════════════════════
[ApiController]
[Route("api/types-utilisateurs")]
[Authorize]
public class TypesUtilisateursController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<object>>> GetAll()
    {
        var types = await db.TypesUtilisateurs
            .Where(t => t.Actif)
            .Select(t => new { t.Id, t.Nom, t.Description })
            .ToListAsync();
        return Ok(types);
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  SOCIETES
// ═══════════════════════════════════════════════════════════════════════════
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class SocietesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<object>>> GetAll()
    {
        var societes = await db.Societes
            .Where(s => s.Actif)
            .Select(s => new { s.Id, s.Nom, s.Address, s.PlanAbonnement })
            .ToListAsync();
        return Ok(societes);
    }
}
