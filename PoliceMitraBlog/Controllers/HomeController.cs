using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliceMitraBlog.Data;
using PoliceMitraBlog.Models;
using System.Diagnostics;

namespace PoliceMitraBlog.Controllers;

public class HomeController(ApplicationDbContext context, ILogger<HomeController> logger) : Controller
{
    private const int PageSize = 6;

    [ResponseCache(Duration = 60, VaryByQueryKeys = ["searchQuery", "sort", "page"])]
    public async Task<IActionResult> Index(string? searchQuery, string sort = "latest", int page = 1)
    {
        logger.LogInformation("Home page requested. Search: {Query}, Sort: {Sort}, Page: {Page}",
            searchQuery, sort, page);

        var query = context.Posts
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        // Search across Title, Content, Author, and Category name
        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            query = query.Where(p =>
                p.Title.Contains(searchQuery) ||
                p.Content.Contains(searchQuery) ||
                p.Author.Contains(searchQuery) ||
                (p.Category != null && p.Category.Name.Contains(searchQuery)));
        }

        // Sorting
        query = sort switch
        {
            "oldest" => query.OrderBy(p => p.CreatedDate),
            _ => query.OrderByDescending(p => p.CreatedDate)
        };

        // Pagination
        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
        page = Math.Clamp(page, 1, Math.Max(1, totalPages));

        var posts = await query
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var viewModel = new BlogListViewModel
        {
            Posts = posts,
            SearchQuery = searchQuery,
            SortOrder = sort,
            CurrentPage = page,
            TotalPages = totalPages,
            TotalCount = totalCount
        };

        return View(viewModel);
    }

    /// <summary>
    /// Serves blog post by SEO slug (/blog/{slug}) or by Id fallback.
    /// </summary>
    public async Task<IActionResult> Details(string? slug, int? id)
    {
        Post? post = null;

        if (!string.IsNullOrWhiteSpace(slug))
        {
            post = await context.Posts
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Comments.Where(c => c.IsApproved).OrderByDescending(c => c.CreatedDate))
                .FirstOrDefaultAsync(p => p.Slug == slug);
        }
        else if (id.HasValue)
        {
            post = await context.Posts
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Comments.Where(c => c.IsApproved).OrderByDescending(c => c.CreatedDate))
                .FirstOrDefaultAsync(p => p.Id == id.Value);

            // Redirect to slug-based URL for SEO
            if (post is not null && !string.IsNullOrWhiteSpace(post.Slug))
            {
                return RedirectToActionPermanent(nameof(Details), new { slug = post.Slug });
            }
        }

        if (post is null)
        {
            logger.LogWarning("Post not found. Slug: {Slug}, Id: {Id}", slug, id);
            return NotFound();
        }

        // Set dynamic SEO meta tags
        ViewData["MetaTitle"] = post.Title;
        ViewData["MetaDescription"] = post.MetaDescription
            ?? (post.Content.Length > 160 ? post.Content[..160] : post.Content);

        return View(post);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    /// <summary>
    /// Handles HTTP status codes (404, 500, etc.) with custom pages.
    /// </summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult StatusCode(int code)
    {
        ViewData["StatusCode"] = code;
        return code switch
        {
            404 => View("NotFound"),
            _ => View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier })
        };
    }
}
