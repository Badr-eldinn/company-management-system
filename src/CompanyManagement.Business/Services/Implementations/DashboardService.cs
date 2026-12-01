using CompanyManagement.Business.Models;
using CompanyManagement.Data.Entities;
using CompanyManagement.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Business.Services;

public class DashboardService : IDashboardService
{
    private readonly IRepository<Employee> _emps;
    private readonly IRepository<Department> _deps;
    private readonly IRepository<LeaveRequest> _leaves;
    public DashboardService(IRepository<Employee> e, IRepository<Department> d, IRepository<LeaveRequest> l)
    { _emps = e; _deps = d; _leaves = l; }

    public async Task<DashboardDto> GetAsync()
    {
        var today = DateTime.Today;
        var dto = new DashboardDto
        {
            Employees = await _emps.Query().CountAsync(e => e.IsActive),
            Departments = await _deps.Query().CountAsync(),
            PendingLeaves = await _leaves.Query().CountAsync(l => l.Status == LeaveStatus.Pending),
            OnLeaveToday = await _leaves.Query().CountAsync(l => l.Status == LeaveStatus.Approved && l.StartDate <= today && l.EndDate >= today),
            MonthlyPayroll = (await _emps.Query().Where(e => e.IsActive).Select(e => e.Salary).ToListAsync()).Sum(),
        };
        var byDep = await _deps.Query().Select(d => new { d.Name, C = d.Employees.Count }).ToListAsync();
        dto.ByDepartment = byDep.Select(x => (x.Name, x.C)).ToList();
        dto.RecentLeaves = (await _leaves.Query().Include(l => l.Employee).OrderByDescending(l => l.CreatedAt).Take(5).ToListAsync())
            .Select(LeaveService.Map).ToList();
        dto.NewestHires = (await _emps.Query().Include(e => e.Department).OrderByDescending(e => e.HireDate).Take(5).ToListAsync())
            .Select(e => new EmployeeDto { Id = e.Id, FullName = e.FullName, JobTitle = e.JobTitle, DepartmentName = e.Department!.Name, HireDate = e.HireDate }).ToList();
        return dto;
    }
}
