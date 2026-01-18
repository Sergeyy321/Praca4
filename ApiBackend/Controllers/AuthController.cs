using Microsoft.AspNetCore.Mvc;
using ApiBackend.Data;
using ApiBackend.Models;
using ApiBackend.Services;

namespace ApiBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    public AuthController(AppDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.UserName) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("Username and password required");

        if (_db.Users.Any(u => u.UserName == req.UserName))
            return Conflict("User already exists");

        var user = new User
        {
            UserName = req.UserName,
            Email = req.Email ?? string.Empty,
            PasswordHash = PasswordHasher.Hash(req.Password),
            Role = req.Role ?? "User"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { user.Id, user.UserName });
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest req)
    {
        var user = _db.Users.SingleOrDefault(u => u.UserName == req.UserName);
        if (user == null) return Unauthorized();
        if (!PasswordHasher.Verify(user.PasswordHash, req.Password)) return Unauthorized();

        var token = _jwt.GenerateToken(user);
        return Ok(new { token });
    }
}
