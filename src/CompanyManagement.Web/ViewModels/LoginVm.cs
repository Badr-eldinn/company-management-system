using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.Web.ViewModels;

public class LoginVm
{
    [Display(Name = "Email")]
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Display(Name = "Password")]
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}
