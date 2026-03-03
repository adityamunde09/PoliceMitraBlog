using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using PoliceMitraBlog.Data;

namespace PoliceMitraBlog.Controllers;

[Route("api")]
[ApiController]
[IgnoreAntiforgeryToken]
[EnableRateLimiting("api")]
public class ApiController(ApplicationDbContext context) : ControllerBase
{
    /// <summary>
    /// Returns all published posts as JSON.
    /// GET /api/posts?page=1&amp;pageSize=10
    /// </summary>
    [HttpGet("posts")]
    [ResponseCache(Duration = 120)]
    public async Task<IActionResult> GetPosts(int page = 1, int pageSize = 10)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);
        page = Math.Max(1, page);

        var totalCount = await context.Posts.CountAsync();

        var posts = await context.Posts
            .AsNoTracking()
            .Include(p => p.Category)
            .OrderByDescending(p => p.CreatedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new
            {
                p.Id,
                p.Title,
                p.Slug,
                p.MetaDescription,
                p.Author,
                p.ImagePath,
                p.CreatedDate,
                Category = p.Category != null ? p.Category.Name : null,
                Url = $"/blog/{p.Slug}"
            })
            .ToListAsync();

        return Ok(new
        {
            totalCount,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            data = posts
        });
    }

    /// <summary>
    /// Returns a single post by slug with approved comments.
    /// GET /api/posts/{slug}
    /// </summary>
    [HttpGet("posts/{slug}")]
    [ResponseCache(Duration = 120)]
    public async Task<IActionResult> GetPost(string slug)
    {
        var post = await context.Posts
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Comments.Where(c => c.IsApproved))
            .FirstOrDefaultAsync(p => p.Slug == slug);

        if (post is null)
            return NotFound(new { error = "Post not found", slug });

        return Ok(new
        {
            post.Id,
            post.Title,
            post.Slug,
            post.Content,
            post.MetaDescription,
            post.Author,
            post.ImagePath,
            post.CreatedDate,
            Category = post.Category?.Name,
            Comments = post.Comments.Select(c => new
            {
                c.Name,
                c.CommentText,
                c.CreatedDate
            })
        });
    }
}
