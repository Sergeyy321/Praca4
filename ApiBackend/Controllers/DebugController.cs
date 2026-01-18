using Microsoft.AspNetCore.Mvc;
using ApiBackend.Data;
using ApiBackend.Models;

namespace ApiBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DebugController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public DebugController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet("users")]
    public IActionResult Users()
    {
        if (!_env.IsDevelopment()) return NotFound();
        var users = _db.Users.Select(u => new { u.Id, u.UserName, u.Email, u.Role }).ToList();
        return Ok(users);
    }

    [HttpPost("clear")]
    public async Task<IActionResult> Clear()
    {
        if (!_env.IsDevelopment()) return NotFound();
        _db.Users.RemoveRange(_db.Users);
        await _db.SaveChangesAsync();
        return Ok();
    }
}
