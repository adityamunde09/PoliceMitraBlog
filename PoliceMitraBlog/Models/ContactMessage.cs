using System.ComponentModel.DataAnnotations;

namespace PoliceMitraBlog.Models;

public class ContactMessage
{
    public int Id { get; set; }

    [Required(ErrorMessage = "नाव आवश्यक आहे")]
    [StringLength(100)]
    [Display(Name = "नाव (Name)")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "ईमेल आवश्यक आहे")]
    [EmailAddress(ErrorMessage = "वैध ईमेल प्रविष्ट करा")]
    [StringLength(150)]
    [Display(Name = "ईमेल (Email)")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "विषय आवश्यक आहे")]
    [StringLength(200)]
    [Display(Name = "विषय (Subject)")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "संदेश आवश्यक आहे")]
    [StringLength(2000)]
    [Display(Name = "संदेश (Message)")]
    public string Message { get; set; } = string.Empty;

    public DateTime SentDate { get; set; } = DateTime.Now;

    public bool IsRead { get; set; }
}
