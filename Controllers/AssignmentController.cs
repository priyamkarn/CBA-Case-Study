using CaseStudy.Api.Data;
using CaseStudy.Api.DTOs;
using CaseStudy.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaseStudy.Api.Controllers;

[ApiController]
[Route("assignments")]
[Authorize]
public class AssignmentController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<AssignmentController> _logger;

    public AssignmentController(AppDbContext db, ILogger<AssignmentController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpPost("create")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> CreateAssignment([FromBody] AssignmentRequest request)
    {
        var username = User.Identity?.Name;
        _logger.LogInformation("Assignment creation request received for title: '{Title}' by admin '{Admin}'",
            request.Title, username);

        var assignment = new Assignment
        {
            Title = request.Title,
            Questions = request.Questions
        };

        _db.Assignments.Add(assignment);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Assignment '{Title}' (ID: {Id}) created successfully by admin '{Admin}'",
            assignment.Title, assignment.Id, username);

        return Ok("Assignment created successfully");
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAssignments()
    {
        var username = User.Identity?.Name;
        _logger.LogInformation("User '{Username}' fetching all assignments", username);

        var assignments = await _db.Assignments.ToListAsync();

        _logger.LogInformation("Retrieved {Count} assignments for user '{Username}'",
            assignments.Count, username);

        return Ok(assignments);
    }

    [HttpPost("submit")]
    [Authorize(Roles = "STUDENT")]
    public async Task<IActionResult> SubmitSolution([FromBody] SolutionRequest request)
    {
        var username = User.Identity?.Name;
        _logger.LogInformation("Solution submission request for assignment ID: {Id} by student '{Student}'",
            request.AssignmentId, username);

        var student = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (student == null)
            return Unauthorized("User not found");

        var assignment = await _db.Assignments.FindAsync(request.AssignmentId);
        if (assignment == null)
        {
            _logger.LogError("Assignment not found with ID: {Id} requested by student '{Student}'",
                request.AssignmentId, username);
            return NotFound("Assignment not found");
        }

        var solution = new Solution
        {
            Assignment = assignment,
            Student = student,
            Answers = request.Answers
        };

        _db.Solutions.Add(solution);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Solution (ID: {SolutionId}) submitted by student '{Student}' for assignment '{Title}'",
            solution.Id, username, assignment.Title);

        return Ok("Solution submitted successfully");
    }

    [HttpPost("mark")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> GiveMarks([FromBody] MarksRequest request)
    {
        var username = User.Identity?.Name;
        _logger.LogInformation("Marks assignment request for solution ID: {SolutionId} with marks: {Marks} by admin '{Admin}'",
            request.SolutionId, request.Marks, username);

        var solution = await _db.Solutions
            .Include(s => s.Student)
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(s => s.Id == request.SolutionId);

        if (solution == null)
        {
            _logger.LogError("Solution not found with ID: {SolutionId} requested by admin '{Admin}'",
                request.SolutionId, username);
            return NotFound("Solution not found");
        }

        var previousMarks = solution.Marks;
        solution.Marks = request.Marks;
        await _db.SaveChangesAsync();

        _logger.LogInformation(
            "Admin '{Admin}' assigned {Marks} marks to solution ID: {SolutionId} for student '{Student}' (assignment: '{Title}', previous marks: {Previous})",
            username, request.Marks, solution.Id, solution.Student.Username,
            solution.Assignment.Title, previousMarks);

        return Ok("Marks updated successfully");
    }
}
