using CompanyManagement.Business.Models;
using CompanyManagement.Data.Entities;
using CompanyManagement.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Business.Services;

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
