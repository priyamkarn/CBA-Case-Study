using CaseStudy.Api.DTOs;

namespace CaseStudy.Api.Services;

public class ExternalApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ExternalApiService> _logger;

    public ExternalApiService(IHttpClientFactory httpClientFactory, ILogger<ExternalApiService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("ExternalApi");
        _logger = logger;
    }

    // ============================================
    // Synchronous Methods (equivalent to RestTemplate)
    // ============================================

    public async Task<List<ExternalDataDto>> GetAllPostsAsync()
    {
        _logger.LogInformation("Fetching all posts");

        try
        {
            var posts = await _httpClient.GetFromJsonAsync<List<ExternalDataDto>>("/posts");
            _logger.LogInformation("Successfully fetched {Count} posts", posts?.Count ?? 0);
            return posts ?? new List<ExternalDataDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching posts");
            throw new InvalidOperationException("Failed to fetch posts", ex);
        }
    }

    public async Task<ExternalDataDto?> GetPostByIdAsync(long id)
    {
        _logger.LogInformation("Fetching post with ID: {Id}", id);

        try
        {
            var post = await _httpClient.GetFromJsonAsync<ExternalDataDto>($"/posts/{id}");
            _logger.LogInformation("Successfully fetched post: {Title}", post?.Title);
            return post;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching post {Id}", id);
            throw new InvalidOperationException($"Failed to fetch post with ID: {id}", ex);
        }
    }

    public async Task<List<ExternalDataDto>> GetPostsByUserIdAsync(long userId)
    {
        _logger.LogInformation("Fetching posts for user ID: {UserId}", userId);

        try
        {
            var posts = await _httpClient.GetFromJsonAsync<List<ExternalDataDto>>($"/posts?userId={userId}");
            _logger.LogInformation("Successfully fetched {Count} posts for user {UserId}", posts?.Count ?? 0, userId);
            return posts ?? new List<ExternalDataDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching posts for user {UserId}", userId);
            throw new InvalidOperationException($"Failed to fetch posts for user: {userId}", ex);
        }
    }
}
