using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PoliceMitraBlog.Data;
using PoliceMitraBlog.Helpers;
using PoliceMitraBlog.Models;

namespace PoliceMitraBlog.Controllers;

[Authorize(Roles = "Admin,Editor")]
public class AdminController(
    ApplicationDbContext context,
    IWebHostEnvironment env,
    ILogger<AdminController> logger) : Controller
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private const long MaxImageSize = 5 * 1024 * 1024; // 5 MB

    /// <summary>
    /// Dashboard with analytics: total posts, categories, comments, recent items.
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var dashboard = new AdminDashboardViewModel
        {
            TotalPosts = await context.Posts.CountAsync(),
            TotalCategories = await context.Categories.CountAsync(),
            TotalComments = await context.Comments.CountAsync(),
            PendingComments = await context.Comments.CountAsync(c => !c.IsApproved),
            RecentPosts = await context.Posts
                .AsNoTracking()
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedDate)
                .Take(5)
                .ToListAsync(),
            RecentComments = await context.Comments
                .AsNoTracking()
                .Include(c => c.Post)
                .OrderByDescending(c => c.CreatedDate)
                .Take(5)
                .ToListAsync()
        };

        return View(dashboard);
    }

    public async Task<IActionResult> Posts()
    {
        var posts = await context.Posts
            .AsNoTracking()
            .Include(p => p.Category)
            .OrderByDescending(p => p.CreatedDate)
            .ToListAsync();

        return View(posts);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = new SelectList(await context.Categories.AsNoTracking().ToListAsync(), "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Post post, IFormFile? featuredImage)
    {
        if (ModelState.IsValid)
        {
            post.CreatedDate = DateTime.Now;
            post.Slug = await GenerateUniqueSlugAsync(post.Title);

            if (string.IsNullOrWhiteSpace(post.MetaDescription) && post.Content.Length > 0)
            {
                post.MetaDescription = post.Content.Length > 160
                    ? post.Content[..160]
                    : post.Content;
            }

            post.ImagePath = await SaveImageAsync(featuredImage);

            context.Posts.Add(post);
            await context.SaveChangesAsync();

            logger.LogInformation("Post created: {Title} (Slug: {Slug})", post.Title, post.Slug);
            return RedirectToAction(nameof(Posts));
        }

        ViewBag.Categories = new SelectList(await context.Categories.AsNoTracking().ToListAsync(), "Id", "Name", post.CategoryId);
        return View(post);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var post = await context.Posts.FindAsync(id);
        if (post is null)
            return NotFound();

        ViewBag.Categories = new SelectList(await context.Categories.AsNoTracking().ToListAsync(), "Id", "Name", post.CategoryId);
        return View(post);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Post post, IFormFile? featuredImage, bool removeImage = false)
    {
        if (id != post.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var existing = await context.Posts.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
                if (existing is null)
                    return NotFound();

                post.Slug = existing.Title != post.Title
                    ? await GenerateUniqueSlugAsync(post.Title, post.Id)
                    : existing.Slug;

                if (string.IsNullOrWhiteSpace(post.MetaDescription) && post.Content.Length > 0)
                {
                    post.MetaDescription = post.Content.Length > 160
                        ? post.Content[..160]
                        : post.Content;
                }

                if (removeImage)
                {
                    DeleteImage(existing.ImagePath);
                    post.ImagePath = null;
                }
                else if (featuredImage is not null)
                {
                    DeleteImage(existing.ImagePath);
                    post.ImagePath = await SaveImageAsync(featuredImage);
                }
                else
                {
                    post.ImagePath = existing.ImagePath;
                }

                context.Update(post);
                await context.SaveChangesAsync();

                logger.LogInformation("Post updated: {Title} (Id: {Id})", post.Title, post.Id);
            }
            catch (DbUpdateConcurrencyException) when (!PostExists(post.Id))
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Posts));
        }

        ViewBag.Categories = new SelectList(await context.Categories.AsNoTracking().ToListAsync(), "Id", "Name", post.CategoryId);
        return View(post);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var post = await context.Posts
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post is null)
            return NotFound();

        return View(post);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var post = await context.Posts.FindAsync(id);
        if (post is not null)
        {
            DeleteImage(post.ImagePath);
            context.Posts.Remove(post);
            await context.SaveChangesAsync();
            logger.LogInformation("Post deleted: {Title} (Id: {Id})", post.Title, post.Id);
        }

        return RedirectToAction(nameof(Posts));
    }

    private bool PostExists(int id) => context.Posts.Any(e => e.Id == id);

    /// <summary>
    /// Generates a unique slug, appending a numeric suffix if a duplicate exists.
    /// </summary>
    private async Task<string> GenerateUniqueSlugAsync(string title, int? excludeId = null)
    {
        var baseSlug = SlugHelper.GenerateSlug(title);
        var slug = baseSlug;
        var counter = 1;

        while (await context.Posts.AnyAsync(p => p.Slug == slug && p.Id != (excludeId ?? 0)))
        {
            slug = $"{baseSlug}-{counter}";
            counter++;
        }

        return slug;
    }

    /// <summary>
    /// Validates and saves an uploaded image to wwwroot/uploads.
    /// </summary>
    private async Task<string?> SaveImageAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return null;

        if (file.Length > MaxImageSize)
        {
            ModelState.AddModelError("featuredImage", "Image size must be less than 5 MB.");
            return null;
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
        {
            ModelState.AddModelError("featuredImage", "Only JPG, PNG, WebP, and GIF images are allowed.");
            return null;
        }

        var uploadsDir = Path.Combine(env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(uploadsDir, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/{fileName}";
    }

    /// <summary>
    /// Deletes an image file from wwwroot if it exists.
    /// </summary>
    private void DeleteImage(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
            return;

        var fullPath = Path.Combine(env.WebRootPath, imagePath.TrimStart('/'));
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
            logger.LogInformation("Deleted image: {Path}", imagePath);
        }
    }
}
