using CompanyManagement.Business.Models;
using CompanyManagement.Data.Entities;
using CompanyManagement.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Business.Services;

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
