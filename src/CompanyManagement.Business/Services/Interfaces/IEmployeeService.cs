using CompanyManagement.Business.Models;

namespace CompanyManagement.Business.Services;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync(string? search, int? departmentId);
    Task<EmployeeDto?> GetAsync(int id);
    Task<EmployeeDto?> GetByEmailAsync(string email);
    Task<ServiceResult> CreateAsync(EmployeeDto dto);
    Task<ServiceResult> UpdateAsync(EmployeeDto dto);
    Task<ServiceResult> DeleteAsync(int id);
}
