using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.Web.ViewModels;

public class UserRowVm
{
    public string Id { get; set; } = "";
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";
    [Display(Name = "Email")]
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
}
