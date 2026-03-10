using CaseStudy.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaseStudy.Api.Controllers;

[ApiController]
[Authorize]
public class UserController : ControllerBase
{
    private readonly AppDbContext _db;

    public UserController(AppDbContext db) => _db = db;

    [HttpGet("user/profile")]
    public async Task<IActionResult> GetProfile()
    {
        var username = User.Identity?.Name;
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);

        if (user == null)
            return NotFound("User not found");

        return Ok(new { user.Id, user.Username, user.Email, user.Role });
    }
}
