using CompanyManagement.Business.Services;
using CompanyManagement.Data.Repositories;

namespace CompanyManagement.Web.Extensions;

public static class BusinessServicesExtensions
{
    /// <summary>Registers the repository and every business service.</summary>
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<ILeaveService, LeaveService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<ITokenService, TokenService>();
        return services;
    }
}
