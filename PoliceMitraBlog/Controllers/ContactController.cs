using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;
using PoliceMitraBlog.Data;
using PoliceMitraBlog.Models;

namespace PoliceMitraBlog.Controllers;

public class ContactController(
    ApplicationDbContext context,
    IConfiguration config,
    ILogger<ContactController> logger) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactMessage model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Save to database
        model.SentDate = DateTime.Now;
        context.ContactMessages.Add(model);
        await context.SaveChangesAsync();

        // Send email notification
        await SendEmailNotificationAsync(model);

        TempData["ContactSuccess"] = "तुमचा संदेश यशस्वीपणे पाठवला गेला! आम्ही लवकरच तुमच्याशी संपर्क साधू.";
        return RedirectToAction(nameof(Index));
    }

    private async Task SendEmailNotificationAsync(ContactMessage model)
    {
        var smtp = config.GetSection("SmtpSettings");
        var host = smtp["Host"];
        var adminEmail = smtp["AdminEmail"];

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(adminEmail))
        {
            logger.LogWarning("SMTP not configured. Skipping email for contact message Id: {Id}", model.Id);
            return;
        }

        try
        {
            using var client = new SmtpClient(host)
            {
                Port = int.Parse(smtp["Port"] ?? "587"),
                EnableSsl = bool.Parse(smtp["EnableSsl"] ?? "true"),
                Credentials = new NetworkCredential(smtp["UserName"], smtp["Password"])
            };

            var mail = new MailMessage
            {
                From = new MailAddress(smtp["FromEmail"] ?? "noreply@policemitra.in", smtp["FromName"] ?? "पोलीस मित्र ब्लॉग"),
                Subject = $"[पोलीस मित्र] संपर्क: {model.Subject}",
                IsBodyHtml = true,
                Body = $"""
                    <h3>नवीन संपर्क संदेश</h3>
                    <p><strong>नाव:</strong> {WebUtility.HtmlEncode(model.Name)}</p>
                    <p><strong>ईमेल:</strong> {WebUtility.HtmlEncode(model.Email)}</p>
                    <p><strong>विषय:</strong> {WebUtility.HtmlEncode(model.Subject)}</p>
                    <hr />
                    <p>{WebUtility.HtmlEncode(model.Message)}</p>
                    <hr />
                    <small>तारीख: {model.SentDate:dd MMM yyyy HH:mm}</small>
                    """
            };
            mail.To.Add(adminEmail);

            await client.SendMailAsync(mail);
            logger.LogInformation("Contact email sent for message Id: {Id}", model.Id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send contact email for message Id: {Id}", model.Id);
        }
    }
}
