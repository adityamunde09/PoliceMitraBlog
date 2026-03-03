using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliceMitraBlog.Data;
using PoliceMitraBlog.Models;

namespace PoliceMitraBlog.Controllers;

public class CommentController(ApplicationDbContext context, ILogger<CommentController> logger) : Controller
{
    /// <summary>
    /// Submits a comment on a post (public, requires moderation).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Comment comment)
    {
        if (!ModelState.IsValid)
        {
            TempData["CommentError"] = "कृपया सर्व फील्ड योग्यरित्या भरा.";
            return RedirectToPost(comment.PostId);
        }

        comment.CreatedDate = DateTime.Now;
        comment.IsApproved = false;

        context.Comments.Add(comment);
        await context.SaveChangesAsync();

        logger.LogInformation("Comment submitted on PostId: {PostId} by {Name}", comment.PostId, comment.Name);
        TempData["CommentSuccess"] = "तुमची प्रतिक्रिया प्राप्त झाली! Admin मंजुरीनंतर दिसेल.";

        return RedirectToPost(comment.PostId);
    }

    /// <summary>
    /// Admin: list all comments with moderation controls.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Moderate()
    {
        var comments = await context.Comments
            .AsNoTracking()
            .Include(c => c.Post)
            .OrderByDescending(c => c.CreatedDate)
            .ToListAsync();

        return View(comments);
    }

    /// <summary>
    /// Admin: approve a pending comment.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var comment = await context.Comments.FindAsync(id);
        if (comment is null)
            return NotFound();

        comment.IsApproved = true;
        await context.SaveChangesAsync();

        logger.LogInformation("Comment approved: Id {Id}", id);
        return RedirectToAction(nameof(Moderate));
    }

    /// <summary>
    /// Admin: reject (delete) a comment.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var comment = await context.Comments.FindAsync(id);
        if (comment is null)
            return NotFound();

        context.Comments.Remove(comment);
        await context.SaveChangesAsync();

        logger.LogInformation("Comment rejected/deleted: Id {Id}", id);
        return RedirectToAction(nameof(Moderate));
    }

    private IActionResult RedirectToPost(int postId)
    {
        var slug = context.Posts
            .Where(p => p.Id == postId)
            .Select(p => p.Slug)
            .FirstOrDefault();

        return !string.IsNullOrWhiteSpace(slug)
            ? RedirectToRoute("blog-post", new { slug })
            : RedirectToAction("Details", "Home", new { id = postId });
    }
}
