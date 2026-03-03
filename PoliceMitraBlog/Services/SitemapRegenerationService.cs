using System.Text;
using Microsoft.EntityFrameworkCore;
using PoliceMitraBlog.Data;

namespace PoliceMitraBlog.Services;

/// <summary>
/// Periodically regenerates a static sitemap.xml file in wwwroot.
/// Runs every 6 hours.
/// </summary>
public class SitemapRegenerationService(
    IServiceScopeFactory scopeFactory,
    IWebHostEnvironment env,
    IConfiguration config,
    ILogger<SitemapRegenerationService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(6);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Delay startup to let the app fully initialize
        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await GenerateSitemapAsync(stoppingToken);
                logger.LogInformation("Sitemap regenerated at {Time}", DateTime.UtcNow);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error regenerating sitemap");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task GenerateSitemapAsync(CancellationToken ct)
    {
        var baseUrl = config["SiteSettings:SiteUrl"] ?? "https://www.policemitra.in";

        using var scope = scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var posts = await context.Posts
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedDate)
            .Select(p => new { p.Slug, p.CreatedDate })
            .ToListAsync(ct);

        var sb = new StringBuilder();
        sb.AppendLine("""<?xml version="1.0" encoding="UTF-8"?>""");
        sb.AppendLine("""<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">""");

        sb.AppendLine("  <url>");
        sb.AppendLine($"    <loc>{baseUrl}/</loc>");
        sb.AppendLine("    <changefreq>daily</changefreq>");
        sb.AppendLine("    <priority>1.0</priority>");
        sb.AppendLine("  </url>");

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

        var sitemapPath = Path.Combine(env.WebRootPath, "sitemap.xml");
        await File.WriteAllTextAsync(sitemapPath, sb.ToString(), Encoding.UTF8, ct);
    }
}
