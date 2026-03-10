using CaseStudy.Api.Data;
using CaseStudy.Api.DTOs;
using CaseStudy.Api.Models;
using CaseStudy.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaseStudy.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwtService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext db, JwtService jwtService, ILogger<AuthController> logger)
    {
        _db = db;
        _jwtService = jwtService;
        _logger = logger;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] AuthRequest request)
    {
        _logger.LogInformation("Login attempt for username: {Username}", request.Username);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
        {
            _logger.LogWarning("Invalid credentials for username: {Username}", request.Username);
            return Unauthorized("Invalid username or password");
        }

        var token = _jwtService.GenerateToken(user);
        _logger.LogInformation("User {Username} logged in successfully", request.Username);

        return Ok(new AuthResponse(token));
    }

    [HttpPost("register")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var adminUsername = User.Identity?.Name;
        _logger.LogInformation("Registration attempt for username: {Username} by admin: {Admin}",
            request.Username, adminUsername);

        if (await _db.Users.AnyAsync(u => u.Username == request.Username))
        {
            _logger.LogWarning("Registration failed: Username {Username} already exists", request.Username);
            return BadRequest("Username already exists");
        }

        if (await _db.Users.AnyAsync(u => u.Email == request.Email))
        {
            _logger.LogWarning("Registration failed: Email {Email} already exists", request.Email);
            return BadRequest("Email already exists");
        }

        var role = Enum.TryParse<Role>(request.Role, true, out var parsedRole)
            ? parsedRole
            : Role.STUDENT;

        var newUser = new User
        {
            Username = request.Username,
            Email = request.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = role
        };

        _db.Users.Add(newUser);
        await _db.SaveChangesAsync();

        _logger.LogInformation("User {Username} registered successfully by admin {Admin} with role {Role}",
            newUser.Username, adminUsername, newUser.Role);

        return Ok("User registered successfully by admin");
    }
}
