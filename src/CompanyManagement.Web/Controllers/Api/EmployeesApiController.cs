using CompanyManagement.Business.Models;
using CompanyManagement.Business.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Web.Controllers.Api;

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
