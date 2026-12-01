using CompanyManagement.Business.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Web.Controllers.Api;

[ApiController, Route("api/departments")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class DepartmentsApiController : ControllerBase
{
    private readonly IDepartmentService _svc;
    public DepartmentsApiController(IDepartmentService s) => _svc = s;
    [HttpGet] public async Task<IActionResult> List() => Ok(await _svc.GetAllAsync());
}
