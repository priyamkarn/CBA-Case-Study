using CaseStudy.Api.DTOs;
using CaseStudy.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CaseStudy.Api.Controllers;

[ApiController]
[Route("api/external")]
[Authorize]
public class ExternalApiController : ControllerBase
{
    private readonly ExternalApiService _externalApiService;

    public ExternalApiController(ExternalApiService externalApiService)
    {
        _externalApiService = externalApiService;
    }

    [HttpGet("posts")]
    public async Task<IActionResult> GetAllPosts()
    {
        var posts = await _externalApiService.GetAllPostsAsync();
        return Ok(posts);
    }

    [HttpGet("posts/{id}")]
    public async Task<IActionResult> GetPostById(long id)
    {
        var post = await _externalApiService.GetPostByIdAsync(id);
        return post is null ? NotFound() : Ok(post);
    }

    [HttpGet("posts/user/{userId}")]
    public async Task<IActionResult> GetPostsByUserId(long userId)
    {
        var posts = await _externalApiService.GetPostsByUserIdAsync(userId);
        return Ok(posts);
    }
}
