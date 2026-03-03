using System.ComponentModel.DataAnnotations;

namespace PoliceMitraBlog.Models;

public class Post
{
    public int Id { get; set; }

    [Required(ErrorMessage = "शीर्षक आवश्यक आहे")]
    [StringLength(200)]
    [Display(Name = "शीर्षक (Title)")]
    public string Title { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Slug (URL)")]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "मजकूर आवश्यक आहे")]
    [Display(Name = "मजकूर (Content)")]
    public string Content { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Meta Description")]
    public string? MetaDescription { get; set; }

    [StringLength(500)]
    [Display(Name = "Featured Image")]
    public string? ImagePath { get; set; }

    [Required(ErrorMessage = "लेखकाचे नाव आवश्यक आहे")]
    [StringLength(100)]
    [Display(Name = "लेखक (Author)")]
    public string Author { get; set; } = string.Empty;

    [Display(Name = "तारीख (Date)")]
    [DataType(DataType.DateTime)]
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    [Display(Name = "वर्ग (Category)")]
    public int? CategoryId { get; set; }

    public Category? Category { get; set; }

    public ICollection<Comment> Comments { get; set; } = [];
}
