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
public class TestsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TestDto>>> GetTests()
    {
        var tests = await db.Tests.AsNoTracking()
            .Include(t => t.Questions)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TestDto(
                t.Id, t.Titre, t.Description, t.Categorie, t.DureeMinutes,
                t.Questions.Count, t.CreatedAt))
            .ToListAsync();

        return Ok(tests);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<QuestionDto>> GetTestQuestions(string id)
    {
        var test = await db.Tests.AsNoTracking()
            .Include(t => t.Questions).ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (test == null) return NotFound();

        var questions = test.Questions.Select(q => new QuestionDto(
            q.Id, q.Enonce, q.Points,
            q.Options.Select(o => new OptionDto(o.Id, o.Texte, false)).ToList() // Don't send correct answers
        )).ToList();

        return Ok(questions);
    }

    [HttpPost("submit/{testId}")]
    public async Task<ActionResult<TestPassationDto>> SubmitTest(string testId, [FromBody] List<ReponseTest> responses)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var test = await db.Tests.Include(t => t.Questions).ThenInclude(q => q.Options).FirstOrDefaultAsync(t => t.Id == testId);
        if (test == null) return NotFound();

        double score = 0;
        foreach (var q in test.Questions)
        {
            var userResp = responses.FirstOrDefault(r => r.QuestionId == q.Id);
            if (userResp != null)
            {
                var correctOption = q.Options.FirstOrDefault(o => o.EstCorrecte);
                if (correctOption != null && correctOption.Id == userResp.OptionId)
                {
                    score += q.Points;
                }
            }
        }

        var passation = new TestPassation
        {
            TestId = testId,
            UtilisateurId = userId!,
            Score = score,
            CompletedAt = DateTime.UtcNow
        };

        db.TestPassations.Add(passation);
        await db.SaveChangesAsync();

        var p = await db.TestPassations
            .Include(x => x.Test)
            .Include(x => x.Utilisateur)
            .FirstAsync(x => x.Id == passation.Id);

        return Ok(new TestPassationDto(p.Id, p.Test!.Titre, p.Utilisateur!.Nom, p.Score, p.CompletedAt));
    }

    [HttpGet("results")]
    public async Task<ActionResult<List<TestPassationDto>>> GetResults()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;

        var query = db.TestPassations.AsNoTracking()
            .Include(p => p.Test)
            .Include(p => p.Utilisateur)
            .AsQueryable();

        if (currentType is not ("Admin" or "SuperAdmin"))
            query = query.Where(p => p.UtilisateurId == userId);

        var results = await query
            .OrderByDescending(p => p.CompletedAt)
            .Select(p => new TestPassationDto(p.Id, p.Test!.Titre, p.Utilisateur!.Nom, p.Score, p.CompletedAt))
            .ToListAsync();

        return Ok(results);
    }

    public record ReponseTest(string QuestionId, string OptionId);
}
