using CompanyManagement.Business.Models;

namespace CompanyManagement.Business.Services;

public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();
    Task<DepartmentDto?> GetAsync(int id);
    Task<ServiceResult> CreateAsync(DepartmentDto dto);
    Task<ServiceResult> UpdateAsync(DepartmentDto dto);
    Task<ServiceResult> DeleteAsync(int id);
}
