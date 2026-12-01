using CompanyManagement.Business.Models;
using CompanyManagement.Data.Entities;

namespace CompanyManagement.Business.Services;

public interface ILeaveService
{
    Task<List<LeaveRequestDto>> GetAllAsync(LeaveStatus? status, int? employeeId = null);
    Task<ServiceResult> SubmitAsync(LeaveRequestDto dto);
    Task<ServiceResult> ReviewAsync(int id, bool approve, string reviewer, string? note);
    Task<ServiceResult> CancelAsync(int id);
}
