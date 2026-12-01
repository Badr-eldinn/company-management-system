using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.Web.ViewModels;

public class RegisterVm
{
    [Display(Name = "Full name")]
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Display(Name = "Email")]
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Display(Name = "Password")]
    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8)] public string Password { get; set; } = "";
    [Display(Name = "Confirm password")]
    [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Passwords do not match.")] public string ConfirmPassword { get; set; } = "";
}
