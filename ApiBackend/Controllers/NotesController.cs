using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ApiBackend.Data;
using ApiBackend.Models;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace ApiBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _db;

    public NotesController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId()
    {
        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return int.TryParse(idClaim, out var id) ? id : 0;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var uid = GetUserId();
        var notes = _db.Notes.Where(n => n.OwnerId == uid).Select(n => new { n.Id, n.Title, n.Content }).ToList();
        return Ok(notes);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateNoteRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Title)) return BadRequest("Title required");
        var uid = GetUserId();
        var note = new Note { Title = req.Title, Content = req.Content, OwnerId = uid };
        _db.Notes.Add(note);
        await _db.SaveChangesAsync();
        return Ok(new { note.Id, note.Title, note.Content });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var uid = GetUserId();
        var note = _db.Notes.SingleOrDefault(n => n.Id == id && n.OwnerId == uid);
        if (note == null) return NotFound();
        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();
        return Ok();
    }
}

public class CreateNoteRequest { public string Title { get; set; } = string.Empty; public string? Content { get; set; } }
