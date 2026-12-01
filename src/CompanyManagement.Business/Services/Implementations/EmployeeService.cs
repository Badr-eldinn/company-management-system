using CompanyManagement.Business.Models;
using CompanyManagement.Data.Entities;
using CompanyManagement.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Business.Services;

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
