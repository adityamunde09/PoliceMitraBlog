using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliceMitraBlog.Data;

namespace PoliceMitraBlog.Controllers;

public class SeoController(ApplicationDbContext context) : Controller
{
    /// <summary>
    /// Generates a dynamic XML sitemap for all published blog posts.
    /// </summary>
    [HttpGet("/sitemap.xml")]
    [ResponseCache(Duration = 3600)]
    public async Task<IActionResult> Sitemap()
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";

        var posts = await context.Posts
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedDate)
            .Select(p => new { p.Slug, p.CreatedDate })
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("""<?xml version="1.0" encoding="UTF-8"?>""");
        sb.AppendLine("""<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">""");

        // Home page
        sb.AppendLine("  <url>");
        sb.AppendLine($"    <loc>{baseUrl}/</loc>");
        sb.AppendLine("    <changefreq>daily</changefreq>");
        sb.AppendLine("    <priority>1.0</priority>");
        sb.AppendLine("  </url>");

        // Blog posts
        foreach (var post in posts)
        {
            var loc = string.IsNullOrWhiteSpace(post.Slug)
                ? $"{baseUrl}/"
                : $"{baseUrl}/blog/{post.Slug}";

            sb.AppendLine("  <url>");
            sb.AppendLine($"    <loc>{loc}</loc>");
            sb.AppendLine($"    <lastmod>{post.CreatedDate:yyyy-MM-dd}</lastmod>");
            sb.AppendLine("    <changefreq>weekly</changefreq>");
            sb.AppendLine("    <priority>0.8</priority>");
            sb.AppendLine("  </url>");
        }

        sb.AppendLine("</urlset>");

        return Content(sb.ToString(), "application/xml", Encoding.UTF8);
    }
}
