using System.ComponentModel.DataAnnotations;

namespace PoliceMitraBlog.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Username आवश्यक आहे")]
    [Display(Name = "Username")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password आवश्यक आहे")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "लक्षात ठेवा")]
    public bool RememberMe { get; set; }
}
