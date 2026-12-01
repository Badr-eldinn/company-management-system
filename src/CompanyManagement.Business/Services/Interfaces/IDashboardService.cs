using CompanyManagement.Business.Models;

namespace CompanyManagement.Business.Services;

public interface IDashboardService { Task<DashboardDto> GetAsync(); }
