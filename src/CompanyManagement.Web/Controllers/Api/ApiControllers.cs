using CompanyManagement.Business.Models;
using CompanyManagement.Business.Services;
using CompanyManagement.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace CompanyManagement.Web.Controllers.Api;

public record TokenRequest(string Email, string Password);

[ApiController, Route("api/auth")]
public class AuthApiController : ControllerBase
{
    private readonly UserManager<AppUser> _users;
    private readonly ITokenService _tokens;
    public AuthApiController(UserManager<AppUser> u, ITokenService t) { _users = u; _tokens = t; }

    /// <summary>Exchange email + password for a JWT.</summary>
    [HttpPost("token")]
    public async Task<IActionResult> Token(TokenRequest req)
    {
        var u = await _users.FindByEmailAsync(req.Email);
        if (u == null || !await _users.CheckPasswordAsync(u, req.Password)) return Unauthorized(new { error = "Invalid credentials" });
        var (token, exp) = _tokens.Create(u.Id, u.Email!, u.FullName, await _users.GetRolesAsync(u));
        return Ok(new { token, expires = exp });
    }
}

[ApiController, Route("api/employees")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class EmployeesApiController : ControllerBase
{
    private readonly IEmployeeService _svc;
    public EmployeesApiController(IEmployeeService s) => _svc = s;

    [HttpGet] public async Task<IActionResult> List(string? search, int? departmentId) => Ok(await _svc.GetAllAsync(search, departmentId));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) { var e = await _svc.GetAsync(id); return e == null ? NotFound() : Ok(e); }

    [HttpPost, Authorize(Roles = "Admin,Manager", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Create(EmployeeDto dto)
    {
        var r = await _svc.CreateAsync(dto);
        return r.Ok ? StatusCode(201) : BadRequest(new { error = r.Error });
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _svc.DeleteAsync(id);
        return r.Ok ? NoContent() : NotFound(new { error = r.Error });
    }
}

[ApiController, Route("api/departments")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class DepartmentsApiController : ControllerBase
{
    private readonly IDepartmentService _svc;
    public DepartmentsApiController(IDepartmentService s) => _svc = s;
    [HttpGet] public async Task<IActionResult> List() => Ok(await _svc.GetAllAsync());
}
