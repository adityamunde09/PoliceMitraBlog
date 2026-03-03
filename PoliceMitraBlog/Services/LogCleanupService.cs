namespace PoliceMitraBlog.Services;

/// <summary>
/// Periodically cleans up old log files from the Logs directory.
/// Runs every 24 hours, removes files older than 30 days.
/// </summary>
public class LogCleanupService(
    IWebHostEnvironment env,
    ILogger<LogCleanupService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);
    private static readonly TimeSpan MaxAge = TimeSpan.FromDays(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                CleanupLogs();
                CleanupTempBackups();
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error during log cleanup");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private void CleanupLogs()
    {
        var logsDir = Path.Combine(env.ContentRootPath, "Logs");
        if (!Directory.Exists(logsDir))
            return;

        var cutoff = DateTime.UtcNow - MaxAge;
        var deleted = 0;

        foreach (var file in Directory.GetFiles(logsDir, "*.log"))
        {
            if (File.GetLastWriteTimeUtc(file) < cutoff)
            {
                File.Delete(file);
                deleted++;
            }
        }

        if (deleted > 0)
        {
            logger.LogInformation("Cleaned up {Count} old log files", deleted);
        }
    }

    private void CleanupTempBackups()
    {
        var backupsDir = Path.Combine(env.ContentRootPath, "Backups");
        if (!Directory.Exists(backupsDir))
            return;

        var cutoff = DateTime.UtcNow - MaxAge;
        var deleted = 0;

        foreach (var file in Directory.GetFiles(backupsDir, "*.bak"))
        {
            if (File.GetLastWriteTimeUtc(file) < cutoff)
            {
                File.Delete(file);
                deleted++;
            }
        }

        if (deleted > 0)
        {
            logger.LogInformation("Cleaned up {Count} old backup files", deleted);
        }
    }
}
