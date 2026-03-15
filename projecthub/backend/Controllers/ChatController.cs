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
public class ChatController(AppDbContext db) : ControllerBase
{
    [HttpGet("messages/{otherUserId}")]
    public async Task<ActionResult<List<ChatMessageDto>>> GetConversation(string otherUserId)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var messages = await db.ChatMessages.AsNoTracking()
            .Include(m => m.Sender).ThenInclude(u => u!.TypeUtilisateur)
            .Include(m => m.Receiver).ThenInclude(u => u!.TypeUtilisateur)
            .Where(m => (m.SenderId == currentUserId && m.ReceiverId == otherUserId) ||
                        (m.SenderId == otherUserId && m.ReceiverId == currentUserId))
            .OrderBy(m => m.SentAt)
            .Select(m => new ChatMessageDto(
                m.Id,
                m.SenderId,
                m.Sender!.Nom,
                m.Sender!.TypeUtilisateur!.Nom,
                m.ReceiverId,
                m.Receiver!.Nom,
                m.Content,
                m.SentAt,
                m.IsRead
            ))
            .ToListAsync();

        return Ok(messages);
    }

    [HttpPost("send")]
    public async Task<ActionResult<ChatMessageDto>> SendMessage([FromBody] SendMessageRequest req)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var message = new ChatMessage
        {
            SenderId = currentUserId!,
            ReceiverId = req.ReceiverId,
            Content = req.Content,
            SentAt = DateTime.UtcNow
        };

        db.ChatMessages.Add(message);
        await db.SaveChangesAsync();

        var m = await db.ChatMessages
            .Include(m => m.Sender).ThenInclude(u => u!.TypeUtilisateur)
            .Include(m => m.Receiver).ThenInclude(u => u!.TypeUtilisateur)
            .FirstAsync(msg => msg.Id == message.Id);

        return Ok(new ChatMessageDto(
            m.Id,
            m.SenderId,
            m.Sender!.Nom,
            m.Sender!.TypeUtilisateur!.Nom,
            m.ReceiverId,
            m.Receiver!.Nom,
            m.Content,
            m.SentAt,
            m.IsRead
        ));
    }

    [HttpGet("users")]
    public async Task<ActionResult<List<object>>> GetChatUsers()
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var currentType = User.FindFirst("TypeUtilisateur")?.Value;
        var currentSocieteId = User.FindFirst("SocieteId")?.Value;

        var query = db.Utilisateurs.AsNoTracking()
            .Include(u => u.TypeUtilisateur)
            .Where(u => u.Id != currentUserId && u.Actif);

        // Limit to same society if not SuperAdmin
        if (currentType != "SuperAdmin")
        {
            query = query.Where(u => u.SocieteId == currentSocieteId);
        }

        var users = await query
            .Select(u => new { u.Id, u.Nom, Type = u.TypeUtilisateur!.Nom })
            .ToListAsync();

        return Ok(users);
    }
}
