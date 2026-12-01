using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CompanyManagement.Business.Models;
using CompanyManagement.Data.Entities;
using CompanyManagement.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CompanyManagement.Business.Services;

public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();
    Task<DepartmentDto?> GetAsync(int id);
    Task<ServiceResult> CreateAsync(DepartmentDto dto);
    Task<ServiceResult> UpdateAsync(DepartmentDto dto);
    Task<ServiceResult> DeleteAsync(int id);
}

public class DepartmentService : IDepartmentService
{
    private readonly IRepository<Department> _repo;
    public DepartmentService(IRepository<Department> repo) => _repo = repo;

    public Task<List<DepartmentDto>> GetAllAsync() => _repo.Query().OrderBy(d => d.Name)
        .Select(d => new DepartmentDto { Id = d.Id, Name = d.Name, Description = d.Description, EmployeeCount = d.Employees.Count })
        .ToListAsync();

    public async Task<DepartmentDto?> GetAsync(int id)
    {
        var d = await _repo.GetByIdAsync(id);
        return d == null ? null : new DepartmentDto { Id = d.Id, Name = d.Name, Description = d.Description };
    }

    public async Task<ServiceResult> CreateAsync(DepartmentDto dto)
    {
        if (await _repo.AnyAsync(d => d.Name == dto.Name)) return ServiceResult.Fail("A department with this name already exists.");
        await _repo.AddAsync(new Department { Name = dto.Name.Trim(), Description = dto.Description });
        await _repo.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> UpdateAsync(DepartmentDto dto)
    {
        var d = await _repo.GetByIdAsync(dto.Id);
        if (d == null) return ServiceResult.Fail("Department not found.");
        if (await _repo.AnyAsync(x => x.Name == dto.Name && x.Id != dto.Id)) return ServiceResult.Fail("A department with this name already exists.");
        d.Name = dto.Name.Trim(); d.Description = dto.Description;
        await _repo.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var d = await _repo.Query().Include(x => x.Employees).FirstOrDefaultAsync(x => x.Id == id);
        if (d == null) return ServiceResult.Fail("Department not found.");
        if (d.Employees.Count > 0) return ServiceResult.Fail("Move or remove the employees in this department first.");
        _repo.Remove(d);
        await _repo.SaveAsync();
        return ServiceResult.Success();
    }
}

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync(string? search, int? departmentId);
    Task<EmployeeDto?> GetAsync(int id);
    Task<EmployeeDto?> GetByEmailAsync(string email);
    Task<ServiceResult> CreateAsync(EmployeeDto dto);
    Task<ServiceResult> UpdateAsync(EmployeeDto dto);
    Task<ServiceResult> DeleteAsync(int id);
}

public class EmployeeService : IEmployeeService
{
    private readonly IRepository<Employee> _repo;
    public EmployeeService(IRepository<Employee> repo) => _repo = repo;

    private static EmployeeDto Map(Employee e) => new()
    {
        Id = e.Id, FullName = e.FullName, Email = e.Email, Phone = e.Phone, JobTitle = e.JobTitle,
        Salary = e.Salary, HireDate = e.HireDate, IsActive = e.IsActive, DepartmentId = e.DepartmentId,
        DepartmentName = e.Department?.Name
    };

    public async Task<List<EmployeeDto>> GetAllAsync(string? search, int? departmentId)
    {
        var q = _repo.Query().Include(e => e.Department).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(e => e.FullName.ToLower().Contains(s) || e.Email.ToLower().Contains(s) || e.JobTitle.ToLower().Contains(s));
        }
        if (departmentId.HasValue) q = q.Where(e => e.DepartmentId == departmentId);
        return (await q.OrderBy(e => e.FullName).ToListAsync()).Select(Map).ToList();
    }

    public async Task<EmployeeDto?> GetAsync(int id)
    {
        var e = await _repo.Query().Include(x => x.Department).FirstOrDefaultAsync(x => x.Id == id);
        return e == null ? null : Map(e);
    }

    public async Task<EmployeeDto?> GetByEmailAsync(string email)
    {
        var e = await _repo.Query().Include(x => x.Department).FirstOrDefaultAsync(x => x.Email == email);
        return e == null ? null : Map(e);
    }

    public async Task<ServiceResult> CreateAsync(EmployeeDto dto)
    {
        if (await _repo.AnyAsync(e => e.Email == dto.Email)) return ServiceResult.Fail("An employee with this email already exists.");
        await _repo.AddAsync(new Employee
        {
            FullName = dto.FullName.Trim(), Email = dto.Email.Trim(), Phone = dto.Phone, JobTitle = dto.JobTitle,
            Salary = dto.Salary, HireDate = dto.HireDate, IsActive = dto.IsActive, DepartmentId = dto.DepartmentId
        });
        await _repo.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> UpdateAsync(EmployeeDto dto)
    {
        var e = await _repo.GetByIdAsync(dto.Id);
        if (e == null) return ServiceResult.Fail("Employee not found.");
        if (await _repo.AnyAsync(x => x.Email == dto.Email && x.Id != dto.Id)) return ServiceResult.Fail("An employee with this email already exists.");
        e.FullName = dto.FullName.Trim(); e.Email = dto.Email.Trim(); e.Phone = dto.Phone; e.JobTitle = dto.JobTitle;
        e.Salary = dto.Salary; e.HireDate = dto.HireDate; e.IsActive = dto.IsActive; e.DepartmentId = dto.DepartmentId;
        await _repo.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var e = await _repo.GetByIdAsync(id);
        if (e == null) return ServiceResult.Fail("Employee not found.");
        _repo.Remove(e);
        await _repo.SaveAsync();
        return ServiceResult.Success();
    }
}

public interface ILeaveService
{
    Task<List<LeaveRequestDto>> GetAllAsync(LeaveStatus? status, int? employeeId = null);
    Task<ServiceResult> SubmitAsync(LeaveRequestDto dto);
    Task<ServiceResult> ReviewAsync(int id, bool approve, string reviewer, string? note);
    Task<ServiceResult> CancelAsync(int id);
}

public class LeaveService : ILeaveService
{
    private readonly IRepository<LeaveRequest> _repo;
    public LeaveService(IRepository<LeaveRequest> repo) => _repo = repo;

    public static LeaveRequestDto Map(LeaveRequest l) => new()
    {
        Id = l.Id, EmployeeId = l.EmployeeId, EmployeeName = l.Employee?.FullName, Type = l.Type,
        StartDate = l.StartDate, EndDate = l.EndDate, Reason = l.Reason, Status = l.Status,
        ReviewedBy = l.ReviewedBy, ReviewNote = l.ReviewNote, Days = l.Days
    };

    public async Task<List<LeaveRequestDto>> GetAllAsync(LeaveStatus? status, int? employeeId = null)
    {
        var q = _repo.Query().Include(l => l.Employee).AsQueryable();
        if (status.HasValue) q = q.Where(l => l.Status == status);
        if (employeeId.HasValue) q = q.Where(l => l.EmployeeId == employeeId);
        return (await q.OrderByDescending(l => l.CreatedAt).ToListAsync()).Select(Map).ToList();
    }

    public async Task<ServiceResult> SubmitAsync(LeaveRequestDto dto)
    {
        if (dto.EndDate.Date < dto.StartDate.Date) return ServiceResult.Fail("End date must be on or after the start date.");
        var overlap = await _repo.AnyAsync(l => l.EmployeeId == dto.EmployeeId
            && (l.Status == LeaveStatus.Pending || l.Status == LeaveStatus.Approved)
            && l.StartDate <= dto.EndDate && l.EndDate >= dto.StartDate);
        if (overlap) return ServiceResult.Fail("This employee already has a leave request that overlaps these dates.");
        await _repo.AddAsync(new LeaveRequest
        {
            EmployeeId = dto.EmployeeId, Type = dto.Type, StartDate = dto.StartDate.Date,
            EndDate = dto.EndDate.Date, Reason = dto.Reason
        });
        await _repo.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ReviewAsync(int id, bool approve, string reviewer, string? note)
    {
        var l = await _repo.GetByIdAsync(id);
        if (l == null) return ServiceResult.Fail("Request not found.");
        if (l.Status != LeaveStatus.Pending) return ServiceResult.Fail("Only pending requests can be reviewed.");
        l.Status = approve ? LeaveStatus.Approved : LeaveStatus.Rejected;
        l.ReviewedBy = reviewer; l.ReviewedAt = DateTime.UtcNow; l.ReviewNote = note;
        await _repo.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> CancelAsync(int id)
    {
        var l = await _repo.GetByIdAsync(id);
        if (l == null) return ServiceResult.Fail("Request not found.");
        if (l.Status != LeaveStatus.Pending) return ServiceResult.Fail("Only pending requests can be cancelled.");
        l.Status = LeaveStatus.Cancelled;
        await _repo.SaveAsync();
        return ServiceResult.Success();
    }
}

public interface IDashboardService { Task<DashboardDto> GetAsync(); }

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

public interface ITokenService { (string Token, DateTime Expires) Create(string userId, string email, string name, IEnumerable<string> roles); }

public class TokenService : ITokenService
{
    private readonly JwtOptions _o;
    public TokenService(IOptions<JwtOptions> o) => _o = o.Value;

    public (string, DateTime) Create(string userId, string email, string name, IEnumerable<string> roles)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, name),
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_o.Key)), SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_o.ExpiryMinutes);
        var jwt = new JwtSecurityToken(_o.Issuer, _o.Audience, claims, expires: expires, signingCredentials: creds);
        return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
    }
}
