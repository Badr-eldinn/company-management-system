using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.Business.Models;

public class DepartmentDto
{
    public int Id { get; set; }
    [Display(Name = "Name")]
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Display(Name = "Description")]
    [StringLength(300)] public string? Description { get; set; }
    public int EmployeeCount { get; set; }
}
