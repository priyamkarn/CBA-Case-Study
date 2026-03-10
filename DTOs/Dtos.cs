namespace CaseStudy.Api.DTOs;

public record AuthRequest(string Username, string Password);

public record AuthResponse(string Token);

public record RegisterRequest(string Username, string Email, string Password, string? Role);

public record AssignmentRequest(string Title, List<string> Questions);

public record SolutionRequest(long AssignmentId, List<string> Answers);

public record MarksRequest(long SolutionId, int Marks);

public class ExternalDataDto
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public long UserId { get; set; }
}
