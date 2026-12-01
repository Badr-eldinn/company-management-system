using System.Diagnostics;
using CompanyManagement.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IDashboardService _dash;
    public HomeController(IDashboardService d) => _dash = d;
    public async Task<IActionResult> Index() => View(await _dash.GetAsync());

    [AllowAnonymous]
    public IActionResult Error() => View();
}
