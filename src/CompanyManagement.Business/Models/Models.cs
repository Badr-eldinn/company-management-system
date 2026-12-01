using System.ComponentModel.DataAnnotations;
using CompanyManagement.Data.Entities;

namespace CompanyManagement.Business.Models;

public class JwtOptions
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "CompanyManagement";
    public string Audience { get; set; } = "CompanyManagement.Clients";
    public int ExpiryMinutes { get; set; } = 60;
}

public class EmployeeDto
{
    public int Id { get; set; }
    [System.ComponentModel.DataAnnotations.Display(Name = "Full name")]
    [Required, StringLength(150)] public string FullName { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "Email")]
    [Required, EmailAddress] public string Email { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "Phone")]
    [Phone] public string? Phone { get; set; }
    [System.ComponentModel.DataAnnotations.Display(Name = "Job title")]
    [Required, StringLength(100)] public string JobTitle { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "Salary (EGP)")]
    [Range(0, 10000000)] public decimal Salary { get; set; }
    [System.ComponentModel.DataAnnotations.Display(Name = "Hire date")]
    [DataType(DataType.Date)] public DateTime HireDate { get; set; } = DateTime.Today;
    [System.ComponentModel.DataAnnotations.Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
    [System.ComponentModel.DataAnnotations.Display(Name = "Department")]
    [Range(1, int.MaxValue, ErrorMessage = "Choose a department")] public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
}

public class DepartmentDto
{
    public int Id { get; set; }
    [System.ComponentModel.DataAnnotations.Display(Name = "Name")]
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "Description")]
    [StringLength(300)] public string? Description { get; set; }
    public int EmployeeCount { get; set; }
}

public class LeaveRequestDto
{
    public int Id { get; set; }
    [System.ComponentModel.DataAnnotations.Display(Name = "Employee")]
    [Range(1, int.MaxValue, ErrorMessage = "Choose an employee")] public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    [System.ComponentModel.DataAnnotations.Display(Name = "Leave type")]
    public LeaveType Type { get; set; }
    [System.ComponentModel.DataAnnotations.Display(Name = "Start date")]
    [DataType(DataType.Date)] public DateTime StartDate { get; set; } = DateTime.Today;
    [System.ComponentModel.DataAnnotations.Display(Name = "End date")]
    [DataType(DataType.Date)] public DateTime EndDate { get; set; } = DateTime.Today;
    [System.ComponentModel.DataAnnotations.Display(Name = "Reason")]
    [StringLength(400)] public string? Reason { get; set; }
    public LeaveStatus Status { get; set; }
    public string? ReviewedBy { get; set; }
    public string? ReviewNote { get; set; }
    public int Days { get; set; }
}

public class DashboardDto
{
    public int Employees { get; set; }
    public int Departments { get; set; }
    public int PendingLeaves { get; set; }
    public int OnLeaveToday { get; set; }
    public decimal MonthlyPayroll { get; set; }
    public List<(string Name, int Count)> ByDepartment { get; set; } = new();
    public List<LeaveRequestDto> RecentLeaves { get; set; } = new();
    public List<EmployeeDto> NewestHires { get; set; } = new();
}

public class ServiceResult
{
    public bool Ok { get; init; }
    public string? Error { get; init; }
    public static ServiceResult Success() => new() { Ok = true };
    public static ServiceResult Fail(string e) => new() { Ok = false, Error = e };
}
