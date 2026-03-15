using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectHub.API.Data;
using ProjectHub.API.DTOs;
using ProjectHub.API.Models;

namespace ProjectHub.API.Controllers;

// ═══════════════════════════════════════════════════════════════════════════
//  PROJETS
// ═══════════════════════════════════════════════════════════════════════════
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjetsController(AppDbContext db) : ControllerBase
{
    private static ProjetDto ToDto(Projet p) => new(
        p.Id, p.Nom, p.Description, p.StartDate, p.FinDate, p.Status, p.Priorite,
        p.ChefProjet?.Nom, p.UtilisateurId,
        p.Taches.Count, p.Membres.Count, p.Actif, p.CreatedAt
    );

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProjetDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? status = null)
    {
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        var query = db.Projets.AsNoTracking()
            .Include(p => p.ChefProjet)
            .Include(p => p.Taches)
            .Include(p => p.Membres)
            .AsQueryable();

        // Multi-tenant: Admin can only see their own society projects
        if (currentType == "Admin" && !string.IsNullOrEmpty(currentSocieteId))
        {
            query = query.Where(p => p.ChefProjet!.SocieteId == currentSocieteId);
        }

        // Non-admin users see only their projects
        if (currentType is not ("SuperAdmin" or "Admin"))
            query = query.Where(p =>
                p.UtilisateurId == currentUserId ||
                p.Membres.Any(m => m.UtilisateurId == currentUserId));

        if (!string.IsNullOrEmpty(search))
            query = query.Where(p => p.Nom.Contains(search));

        if (!string.IsNullOrEmpty(status))
            query = query.Where(p => p.Status == status);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => ToDto(p))
            .ToListAsync();

        return Ok(new PagedResult<ProjetDto>(items, total, page, pageSize,
            (int)Math.Ceiling((double)total / pageSize)));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjetDto>> GetById(string id)
    {
        var p = await db.Projets.AsNoTracking()
            .Include(x => x.ChefProjet)
            .Include(x => x.Taches)
            .Include(x => x.Membres)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p is null) return NotFound();

        // Security check for multi-tenancy
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;
        if (currentType == "Admin" && p.ChefProjet?.SocieteId != currentSocieteId) return Forbid();

        return Ok(ToDto(p));
    }

    [HttpPost]
    public async Task<ActionResult<ProjetDto>> Create([FromBody] CreateProjetRequest req)
    {
        var canCreate = User.FindFirst("CanCreateProject")?.Value == "true";
        if (!canCreate) return Forbid();

        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        var projet = new Projet
        {
            Nom = req.Nom, Description = req.Description,
            StartDate = req.StartDate, FinDate = req.FinDate,
            Status = req.Status, Priorite = req.Priorite,
            UtilisateurId = currentUserId! // Force project creator to be the current user
        };
        db.Projets.Add(projet);
        await db.SaveChangesAsync();

        projet = await db.Projets
            .Include(p => p.ChefProjet).Include(p => p.Taches).Include(p => p.Membres)
            .FirstAsync(p => p.Id == projet.Id);

        return CreatedAtAction(nameof(GetById), new { id = projet.Id }, ToDto(projet));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProjetDto>> Update(string id, [FromBody] UpdateProjetRequest req)
    {
        var canCreate = User.FindFirst("CanCreateProject")?.Value == "true";
        if (!canCreate) return Forbid();

        var projet = await db.Projets
            .Include(p => p.ChefProjet).Include(p => p.Taches).Include(p => p.Membres)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (projet is null) return NotFound();

        projet.Nom = req.Nom; projet.Description = req.Description;
        projet.FinDate = req.FinDate; projet.Status = req.Status;
        projet.Priorite = req.Priorite; projet.Actif = req.Actif;

        await db.SaveChangesAsync();
        return Ok(ToDto(projet));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var canCreate = User.FindFirst("CanCreateProject")?.Value == "true";
        if (!canCreate) return Forbid();

        var p = await db.Projets.FindAsync(id);
        if (p is null) return NotFound();
        p.Actif = false;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("{id}/membres")]
    public async Task<ActionResult<List<object>>> GetMembres(string id)
    {
        var membres = await db.MembresDuProjet
            .Include(m => m.Utilisateur)
            .Where(m => m.ProjetId == id && m.Actif)
            .Select(m => new { m.Id, m.UtilisateurId, Nom = m.Utilisateur!.Nom, m.RoleProjet })
            .ToListAsync();
        return Ok(membres);
    }

    [HttpPost("{id}/membres")]
    public async Task<IActionResult> AddMembre(string id, [FromBody] AddMembreRequest req)
    {
        var membre = new MembreDuProjet
        {
            ProjetId = id,
            UtilisateurId = req.UtilisateurId,
            RoleProjet = req.RoleProjet
        };
        db.MembresDuProjet.Add(membre);
        await db.SaveChangesAsync();
        return Ok(new { message = "Membre ajouté." });
    }
}

public record AddMembreRequest(string UtilisateurId, string? RoleProjet);

// ═══════════════════════════════════════════════════════════════════════════
//  TACHES
// ═══════════════════════════════════════════════════════════════════════════
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TachesController(AppDbContext db) : ControllerBase
{
    private static TacheDto ToDto(Tache t) => new(
        t.Id, t.ProjetId, t.Projet?.Nom, t.Titre, t.Description,
        t.Statut, t.Priorite, t.DateLimite, t.TempsEstime, t.TempsReel,
        t.DevComment, t.TestComment, t.Actif, t.CreatedAt,
        t.Assignations.Select(a => a.Utilisateur?.Nom ?? "").ToList(),
        t.Assignations.Select(a => a.UtilisateurId).ToList()
    );

    [HttpGet]
    public async Task<ActionResult<PagedResult<TacheDto>>> GetAll(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string? projetId = null, [FromQuery] string? statut = null)
    {
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        var query = db.Taches.AsNoTracking()
            .Include(t => t.Projet)
            .Include(t => t.Assignations).ThenInclude(a => a.Utilisateur)
            .AsQueryable();

        // Multi-tenant: Admin can only see their own society tasks
        if (currentType == "Admin" && !string.IsNullOrEmpty(currentSocieteId))
            query = query.Where(t => t.Projet!.ChefProjet!.SocieteId == currentSocieteId);

        if (currentType is not ("SuperAdmin" or "Admin"))
            query = query.Where(t => t.Assignations.Any(a => a.UtilisateurId == currentUserId));

        if (!string.IsNullOrEmpty(projetId)) query = query.Where(t => t.ProjetId == projetId);
        if (!string.IsNullOrEmpty(statut)) query = query.Where(t => t.Statut == statut);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => ToDto(t))
            .ToListAsync();

        return Ok(new PagedResult<TacheDto>(items, total, page, pageSize,
            (int)Math.Ceiling((double)total / pageSize)));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TacheDto>> GetById(string id)
    {
        var t = await db.Taches.AsNoTracking()
            .Include(t => t.Projet)
            .Include(t => t.Assignations).ThenInclude(a => a.Utilisateur)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (t is null) return NotFound();

        // Security check for multi-tenancy
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;
        if (currentType == "Admin" && t.Projet?.ChefProjet?.SocieteId != currentSocieteId) return Forbid();

        return Ok(ToDto(t));
    }

    [HttpPost]
    public async Task<ActionResult<TacheDto>> Create([FromBody] CreateTacheRequest req)
    {
        var canCreate = User.FindFirst("CanCreateTask")?.Value == "true";
        if (!canCreate) return Forbid();

        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        // Verify project belongs to society if admin
        var projet = await db.Projets.Include(p => p.ChefProjet).FirstOrDefaultAsync(p => p.Id == req.ProjetId);
        if (projet == null) return BadRequest("Projet non trouvé.");
        if (currentType == "Admin" && projet.ChefProjet?.SocieteId != currentSocieteId) return Forbid();

        var tache = new Tache
        {
            ProjetId = req.ProjetId,
            Titre = req.Titre,
            Description = req.Description,
            Statut = req.Statut,
            Priorite = req.Priorite,
            DateLimite = req.DateLimite,
            TempsEstime = req.TempsEstime
        };

        db.Taches.Add(tache);

        if (req.AssignesIds != null)
        {
            foreach (var userId in req.AssignesIds)
            {
                db.TacheAssignations.Add(new TacheAssignation { TacheId = tache.Id, UtilisateurId = userId });
            }
        }

        await db.SaveChangesAsync();

        tache = await db.Taches
            .Include(t => t.Projet)
            .Include(t => t.Assignations).ThenInclude(a => a.Utilisateur)
            .FirstAsync(t => t.Id == tache.Id);

        return CreatedAtAction(nameof(GetById), new { id = tache.Id }, ToDto(tache));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TacheDto>> Update(string id, [FromBody] UpdateTacheRequest req)
    {
        var canCreate = User.FindFirst("CanCreateTask")?.Value == "true";
        if (!canCreate) return Forbid();

        var tache = await db.Taches
            .Include(t => t.Assignations)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tache == null) return NotFound();

        tache.Titre = req.Titre;
        tache.Description = req.Description;
        tache.Statut = req.Statut;
        tache.Priorite = req.Priorite;
        tache.DateLimite = req.DateLimite;
        tache.TempsEstime = req.TempsEstime;
        tache.TempsReel = req.TempsReel;
        tache.DevComment = req.DevComment;
        tache.TestComment = req.TestComment;
        tache.Actif = req.Actif;

        // Update assignations
        db.TacheAssignations.RemoveRange(tache.Assignations);
        if (req.AssignesIds != null)
        {
            foreach (var userId in req.AssignesIds)
            {
                db.TacheAssignations.Add(new TacheAssignation { TacheId = tache.Id, UtilisateurId = userId });
            }
        }

        await db.SaveChangesAsync();

        tache = await db.Taches
            .Include(t => t.Projet)
            .Include(t => t.Assignations).ThenInclude(a => a.Utilisateur)
            .FirstAsync(t => t.Id == tache.Id);

        return Ok(ToDto(tache));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var t = await db.Taches.FindAsync(id);
        if (t is null) return NotFound();
        t.Actif = false;
        await db.SaveChangesAsync();
        return NoContent();
    }
}
