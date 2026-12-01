namespace CompanyManagement.Business.Models;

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
