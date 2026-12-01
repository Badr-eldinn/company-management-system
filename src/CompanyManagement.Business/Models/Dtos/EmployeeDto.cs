using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.Business.Models;

public class EmployeeDto
{
    public int Id { get; set; }
    [Display(Name = "Full name")]
    [Required, StringLength(150)] public string FullName { get; set; } = "";
    [Display(Name = "Email")]
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Display(Name = "Phone")]
    [Phone] public string? Phone { get; set; }
    [Display(Name = "Job title")]
    [Required, StringLength(100)] public string JobTitle { get; set; } = "";
    [Display(Name = "Salary (EGP)")]
    [Range(0, 10000000)] public decimal Salary { get; set; }
    [Display(Name = "Hire date")]
    [DataType(DataType.Date)] public DateTime HireDate { get; set; } = DateTime.Today;
    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
    [Display(Name = "Department")]
    [Range(1, int.MaxValue, ErrorMessage = "Choose a department")] public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
}
