using CompanyManagement.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Data;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Employee = "Employee";
    public static readonly string[] All = { Admin, Manager, Employee };
}

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, UserManager<AppUser> users, RoleManager<IdentityRole> roles)
    {
        await db.Database.EnsureCreatedAsync();

        foreach (var r in Roles.All)
            if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole(r));

        await EnsureUser(users, "admin@company.com", "System Admin", "Admin@123", Roles.Admin);
        await EnsureUser(users, "manager@company.com", "Mona Hassan", "Manager@123", Roles.Manager);
        await EnsureUser(users, "employee@company.com", "Omar Adel", "Employee@123", Roles.Employee);

        if (await db.Departments.AnyAsync()) return;

        var deps = new[]
        {
            new Department { Name = "Engineering", Description = "Software development and infrastructure" },
            new Department { Name = "Human Resources", Description = "Hiring, payroll and employee relations" },
            new Department { Name = "Sales", Description = "Client acquisition and account management" },
            new Department { Name = "Finance", Description = "Accounting, budgeting and reporting" },
        };
        db.Departments.AddRange(deps);
        await db.SaveChangesAsync();

        var emps = new[]
        {
            E("Omar Adel", "employee@company.com", "Backend Developer", 28000, deps[0], "01000000001", 420),
            E("Mona Hassan", "manager@company.com", "Engineering Manager", 52000, deps[0], "01000000002", 1500),
            E("Sara Khaled", "sara.khaled@company.com", "QA Engineer", 22000, deps[0], "01000000003", 300),
            E("Youssef Nabil", "youssef.nabil@company.com", "HR Specialist", 20000, deps[1], "01000000004", 700),
            E("Laila Samir", "laila.samir@company.com", "HR Manager", 38000, deps[1], "01000000005", 1200),
            E("Karim Fathy", "karim.fathy@company.com", "Sales Executive", 18000, deps[2], "01000000006", 200),
            E("Nour Ibrahim", "nour.ibrahim@company.com", "Account Manager", 26000, deps[2], "01000000007", 650),
            E("Hany Mostafa", "hany.mostafa@company.com", "Senior Accountant", 30000, deps[3], "01000000008", 980),
        };
        db.Employees.AddRange(emps);
        await db.SaveChangesAsync();

        var today = DateTime.Today;
        db.LeaveRequests.AddRange(
            new LeaveRequest { EmployeeId = emps[0].Id, Type = LeaveType.Annual, StartDate = today.AddDays(10), EndDate = today.AddDays(14), Reason = "Family trip", Status = LeaveStatus.Pending },
            new LeaveRequest { EmployeeId = emps[2].Id, Type = LeaveType.Sick, StartDate = today.AddDays(-3), EndDate = today.AddDays(-2), Reason = "Flu", Status = LeaveStatus.Approved, ReviewedBy = "Mona Hassan", ReviewedAt = today.AddDays(-3) },
            new LeaveRequest { EmployeeId = emps[5].Id, Type = LeaveType.Unpaid, StartDate = today.AddDays(20), EndDate = today.AddDays(27), Reason = "Personal", Status = LeaveStatus.Rejected, ReviewedBy = "Laila Samir", ReviewedAt = today, ReviewNote = "Peak sales period" },
            new LeaveRequest { EmployeeId = emps[6].Id, Type = LeaveType.Annual, StartDate = today.AddDays(30), EndDate = today.AddDays(34), Reason = "Vacation", Status = LeaveStatus.Pending });
        await db.SaveChangesAsync();
    }

    private static Employee E(string name, string email, string title, decimal salary, Department d, string phone, int daysAgo) => new()
    {
        FullName = name, Email = email, JobTitle = title, Salary = salary, DepartmentId = d.Id,
        Phone = phone, HireDate = DateTime.Today.AddDays(-daysAgo)
    };

    private static async Task EnsureUser(UserManager<AppUser> um, string email, string name, string pw, string role)
    {
        if (await um.FindByEmailAsync(email) != null) return;
        var u = new AppUser { UserName = email, Email = email, FullName = name, EmailConfirmed = true };
        var res = await um.CreateAsync(u, pw);
        if (res.Succeeded) await um.AddToRoleAsync(u, role);
    }
}
