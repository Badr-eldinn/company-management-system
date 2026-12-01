using CompanyManagement.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.Business.Models;

public class LeaveRequestDto
{
    public int Id { get; set; }
    [Display(Name = "Employee")]
    [Range(1, int.MaxValue, ErrorMessage = "Choose an employee")] public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    [Display(Name = "Leave type")]
    public LeaveType Type { get; set; }
    [Display(Name = "Start date")]
    [DataType(DataType.Date)] public DateTime StartDate { get; set; } = DateTime.Today;
    [Display(Name = "End date")]
    [DataType(DataType.Date)] public DateTime EndDate { get; set; } = DateTime.Today;
    [Display(Name = "Reason")]
    [StringLength(400)] public string? Reason { get; set; }
    public LeaveStatus Status { get; set; }
    public string? ReviewedBy { get; set; }
    public string? ReviewNote { get; set; }
    public int Days { get; set; }
}
