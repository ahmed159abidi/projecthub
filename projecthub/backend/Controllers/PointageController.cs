using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectHub.API.Data;
using ProjectHub.API.DTOs;
using ProjectHub.API.Models;
using System.Security.Claims;

namespace ProjectHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PointageController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PointageDto>>> GetAll([FromQuery] string? userId = null)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        var query = db.Pointages.AsNoTracking()
            .Include(p => p.Utilisateur)
            .Include(p => p.Type)
            .AsQueryable();

        // Multi-tenant filtering
        if (currentType == "Admin")
        {
            query = query.Where(p => p.Utilisateur!.SocieteId == currentSocieteId);
        }
        else if (currentType != "SuperAdmin")
        {
            query = query.Where(p => p.UtilisateurId == currentUserId);
        }

        if (!string.IsNullOrEmpty(userId))
            query = query.Where(p => p.UtilisateurId == userId);

        var pointages = await query
            .OrderByDescending(p => p.Date)
            .Select(p => new PointageDto(
                p.Id, p.UtilisateurId, p.Utilisateur!.Nom, p.TypeId, p.Type!.Nom,
                p.Date, p.HeureEntree, p.HeureSortie, p.Duree, p.Note))
            .ToListAsync();

        return Ok(pointages);
    }

    [HttpPost]
    public async Task<ActionResult<PointageDto>> Create([FromBody] CreatePointageRequest req)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        // Users can only point for themselves unless admin
        var targetUserId = req.UtilisateurId ?? currentUserId;
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        if (currentType is not ("Admin" or "SuperAdmin") && targetUserId != currentUserId)
            return Forbid();

        var pointage = new Pointage
        {
            UtilisateurId = targetUserId!,
            TypeId = req.TypeId,
            Date = req.Date,
            HeureEntree = req.HeureEntree,
            HeureSortie = req.HeureSortie,
            Duree = (req.HeureSortie - req.HeureEntree).TotalHours,
            Note = req.Note
        };

        db.Pointages.Add(pointage);
        await db.SaveChangesAsync();

        var p = await db.Pointages
            .Include(x => x.Utilisateur)
            .Include(x => x.Type)
            .FirstAsync(x => x.Id == pointage.Id);

        return Ok(new PointageDto(p.Id, p.UtilisateurId, p.Utilisateur!.Nom, p.TypeId, p.Type!.Nom,
            p.Date, p.HeureEntree, p.HeureSortie, p.Duree, p.Note));
    }

    [HttpGet("types")]
    public async Task<ActionResult<List<object>>> GetTypes()
    {
        var types = await db.TypesPointage.AsNoTracking()
            .Where(t => t.Actif)
            .Select(t => new { t.Id, t.Nom })
            .ToListAsync();
        return Ok(types);
    }
}
