using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliceMitraBlog.Data;

namespace PoliceMitraBlog.Controllers;

[Authorize(Roles = "Admin")]
public class BackupController(
    ApplicationDbContext context,
    IWebHostEnvironment env,
    ILogger<BackupController> logger) : Controller
{
    /// <summary>
    /// Creates a SQLite database backup by copying the db file.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBackup()
    {
        var backupDir = Path.Combine(env.ContentRootPath, "Backups");
        Directory.CreateDirectory(backupDir);

        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var backupFileName = $"PoliceMitraBlog_{timestamp}.db";
        var backupPath = Path.Combine(backupDir, backupFileName);

        try
        {
            // Checkpoint WAL to ensure all data is in the main db file
            await context.Database.ExecuteSqlRawAsync("PRAGMA wal_checkpoint(FULL);");

            var dbPath = Path.Combine(env.ContentRootPath, "Data", "blog.db");
            if (!System.IO.File.Exists(dbPath))
            {
                TempData["BackupError"] = "Database file सापडली नाही.";
                return RedirectToAction("Index", "Admin");
            }

            System.IO.File.Copy(dbPath, backupPath, overwrite: true);

            logger.LogInformation("Database backup created: {Path}", backupPath);

            var fileBytes = await System.IO.File.ReadAllBytesAsync(backupPath);
            return File(fileBytes, "application/octet-stream", backupFileName);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database backup failed");
            TempData["BackupError"] = $"Backup अयशस्वी: {ex.Message}";
            return RedirectToAction("Index", "Admin");
        }
    }
}
