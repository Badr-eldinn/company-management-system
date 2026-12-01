using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.Web.ViewModels;

public class LoginVm
{
    [System.ComponentModel.DataAnnotations.Display(Name = "Email")]
    [Required, EmailAddress] public string Email { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "Password")]
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class RegisterVm
{
    [System.ComponentModel.DataAnnotations.Display(Name = "Full name")]
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "Email")]
    [Required, EmailAddress] public string Email { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "Password")]
    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8)] public string Password { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "Confirm password")]
    [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Passwords do not match.")] public string ConfirmPassword { get; set; } = "";
}

public class UserRowVm
{
    public string Id { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "Full name")]
    public string FullName { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "Email")]
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
}
