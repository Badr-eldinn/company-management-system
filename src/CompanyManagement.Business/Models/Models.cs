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
    [Required, StringLength(150)] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Phone] public string? Phone { get; set; }
    [Required, StringLength(100)] public string JobTitle { get; set; } = "";
    [Range(0, 10000000)] public decimal Salary { get; set; }
    [DataType(DataType.Date)] public DateTime HireDate { get; set; } = DateTime.Today;
    public bool IsActive { get; set; } = true;
    [Required(ErrorMessage = "Choose a department")] public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
}

public class DepartmentDto
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [StringLength(300)] public string? Description { get; set; }
    public int EmployeeCount { get; set; }
}

public class LeaveRequestDto
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Choose an employee")] public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public LeaveType Type { get; set; }
    [DataType(DataType.Date)] public DateTime StartDate { get; set; } = DateTime.Today;
    [DataType(DataType.Date)] public DateTime EndDate { get; set; } = DateTime.Today;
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
