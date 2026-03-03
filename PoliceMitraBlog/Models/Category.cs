using System.ComponentModel.DataAnnotations;

namespace PoliceMitraBlog.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "वर्गाचे नाव आवश्यक आहे")]
    [StringLength(100)]
    [Display(Name = "वर्ग (Category)")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Post> Posts { get; set; } = [];
}
