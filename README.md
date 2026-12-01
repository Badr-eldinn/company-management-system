# Company Management System

An internal company management web application built with **ASP.NET Core MVC** using a **Three-Tier Architecture**. It manages employees, departments and organizational workflows (leave requests with an approval flow), with cookie login through **ASP.NET Core Identity** and **JWT** protected REST endpoints.

**Stack:** C#, ASP.NET Core MVC (.NET 9), EF Core, SQL Server, Identity, JWT

## Architecture

```
src/
  CompanyManagement.Data
    Entities/              one file per entity (AppUser, Department, Employee, LeaveRequest)
      Enums/               LeaveType, LeaveStatus (one file each)
    Repositories/          IRepository and Repository, separate files
    AppDbContext.cs, DbSeeder.cs, Roles.cs
  CompanyManagement.Business
    Models/Dtos/           EmployeeDto, DepartmentDto, LeaveRequestDto, DashboardDto
    Models/Options/        JwtOptions
    Models/Common/         ServiceResult
    Services/Interfaces/   IDepartmentService, IEmployeeService, ILeaveService, IDashboardService, ITokenService
    Services/Implementations/  one class per service
  CompanyManagement.Web
    Controllers/           one controller per file (MVC)
    Controllers/Api/       AuthApiController, EmployeesApiController, DepartmentsApiController, TokenRequest
    ViewModels/            LoginVm, RegisterVm, UserRowVm
    Extensions/            service registration split into Database, Authentication and Business services
    Program.cs             only wires the extensions together
```

The web layer only talks to services. Services talk to repositories. Nothing in the UI touches the DbContext.

## Features

- **Login / register** with ASP.NET Core Identity (password rules, lockout after 5 failed attempts)
- **Roles:** Admin, Manager, Employee, enforced on pages and API
  - Employee: view directory, submit and cancel own leave requests
  - Manager: add/edit employees and departments, approve or reject leave
  - Admin: everything, plus delete and the Users & Roles page
- **Dashboard:** headcount, departments, pending leave, who is on leave today, payroll, headcount per department, newest hires
- **Employees:** CRUD, search, filter by department, details page
- **Departments:** CRUD, cannot delete a department that still has employees
- **Leave workflow:** submit, overlap check, approve / reject with reviewer recorded, cancel, status tabs
- **JWT REST API** (`/api/auth/token`, `/api/employees`, `/api/departments`)
- Dark, low-contrast theme that is easy on the eyes

## Run it

Requires the [.NET 9 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/CompanyManagement.Web
```

Open the URL printed in the console. The database is created and seeded on first run.

By default the app uses **SQL Server** (the `SqlServer` connection string in `src/CompanyManagement.Web/appsettings.json`, pointing at SQL Server LocalDB which ships with Visual Studio). Edit that connection string to point at your own SQL Server instance.

Demo accounts:

| Role | Email | Password |
| --- | --- | --- |
| Admin | admin@company.com | Admin@123 |
| Manager | manager@company.com | Manager@123 |
| Employee | employee@company.com | Employee@123 |

### JWT API example

```bash
curl -X POST http://localhost:5000/api/auth/token -H "Content-Type: application/json" \
  -d '{"email":"manager@company.com","password":"Manager@123"}'

curl http://localhost:5000/api/employees -H "Authorization: Bearer <token>"
```

Change `Jwt:Key` in `appsettings.json` (or set it as an environment variable) before deploying anywhere real.

## Screenshots

| | |
| --- | --- |
| ![Login](docs/screenshots/01-login.png) | ![Dashboard](docs/screenshots/03-dashboard.png) |
| ![Employees](docs/screenshots/04-employees.png) | ![Leave requests](docs/screenshots/08-leaves.png) |
