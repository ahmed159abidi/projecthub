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
public class RhController(AppDbContext db) : ControllerBase
{
    // ─── Congés ─────────────────────────────────────────────────────────────
    [HttpGet("conges")]
    public async Task<ActionResult<List<CongeDto>>> GetConges()
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        var query = db.Conges.AsNoTracking()
            .Include(c => c.Utilisateur)
            .AsQueryable();

        // Admin sees all in society, User sees only theirs
        if (currentType is "Admin" or "SuperAdmin")
        {
            if (currentType == "Admin")
                query = query.Where(c => c.Utilisateur!.SocieteId == currentSocieteId);
        }
        else
        {
            query = query.Where(c => c.UtilisateurId == currentUserId);
        }

        var conges = await query
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CongeDto(
                c.Id, c.UtilisateurId, c.Utilisateur!.Nom, c.DateDebut, c.DateFin,
                c.Type, c.Statut, c.Motif, c.CreatedAt))
            .ToListAsync();

        return Ok(conges);
    }

    [HttpPost("conges")]
    public async Task<ActionResult<CongeDto>> CreateConge([FromBody] CreateCongeRequest req)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var conge = new Conge
        {
            UtilisateurId = userId!,
            DateDebut = req.DateDebut,
            DateFin = req.DateFin,
            Type = req.Type,
            Motif = req.Motif
        };

        db.Conges.Add(conge);
        await db.SaveChangesAsync();

        var c = await db.Conges.Include(x => x.Utilisateur).FirstAsync(x => x.Id == conge.Id);
        return Ok(new CongeDto(c.Id, c.UtilisateurId, c.Utilisateur!.Nom, c.DateDebut, c.DateFin, c.Type, c.Statut, c.Motif, c.CreatedAt));
    }

    [HttpPut("conges/{id}/statut")]
    public async Task<IActionResult> UpdateCongeStatut(string id, [FromBody] string statut)
    {
        var canApprove = User.FindFirst("CanApproveConges")?.Value == "true";
        if (!canApprove) return Forbid();

        var conge = await db.Conges.FindAsync(id);
        if (conge == null) return NotFound();

        conge.Statut = statut;
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ─── Absences ────────────────────────────────────────────────────────────
    [HttpGet("absences")]
    public async Task<ActionResult<List<AbsenceDto>>> GetAbsences()
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        var query = db.Absences.AsNoTracking()
            .Include(a => a.Utilisateur)
            .AsQueryable();

        if (currentType is "Admin" or "SuperAdmin")
        {
            if (currentType == "Admin")
                query = query.Where(a => a.Utilisateur!.SocieteId == currentSocieteId);
        }
        else
        {
            query = query.Where(a => a.UtilisateurId == currentUserId);
        }

        var absences = await query
            .OrderByDescending(a => a.Date)
            .Select(a => new AbsenceDto(
                a.Id, a.UtilisateurId, a.Utilisateur!.Nom, a.Date, a.Justification, a.Justifie, a.CreatedAt))
            .ToListAsync();

        return Ok(absences);
    }
}
