using System.ComponentModel.DataAnnotations;

namespace PoliceMitraBlog.Models;

public class Comment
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

    [Required(ErrorMessage = "प्रतिक्रिया आवश्यक आहे")]
    [StringLength(1000)]
    [Display(Name = "प्रतिक्रिया (Comment)")]
    public string CommentText { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    [Display(Name = "मंजूर (Approved)")]
    public bool IsApproved { get; set; }

    public int PostId { get; set; }

    public Post? Post { get; set; }
}
