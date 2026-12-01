using CompanyManagement.Business.Models;
using CompanyManagement.Business.Services;
using CompanyManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Web.Controllers;

[Authorize]
public class DepartmentsController : Controller
{
    private readonly IDepartmentService _svc;
    public DepartmentsController(IDepartmentService s) => _svc = s;

    public async Task<IActionResult> Index() => View(await _svc.GetAllAsync());

    [Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
    public IActionResult Create() => View("Form", new DepartmentDto());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
    public async Task<IActionResult> Create(DepartmentDto dto)
    {
        if (!ModelState.IsValid) return View("Form", dto);
        var r = await _svc.CreateAsync(dto);
        if (!r.Ok) { ModelState.AddModelError("", r.Error!); return View("Form", dto); }
        TempData["Success"] = "Department created.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
    public async Task<IActionResult> Edit(int id)
    {
        var d = await _svc.GetAsync(id);
        return d == null ? NotFound() : View("Form", d);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
    public async Task<IActionResult> Edit(DepartmentDto dto)
    {
        if (!ModelState.IsValid) return View("Form", dto);
        var r = await _svc.UpdateAsync(dto);
        if (!r.Ok) { ModelState.AddModelError("", r.Error!); return View("Form", dto); }
        TempData["Success"] = "Department updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _svc.DeleteAsync(id);
        if (r.Ok) TempData["Success"] = "Department deleted."; else TempData["Error"] = r.Error;
        return RedirectToAction(nameof(Index));
    }
}
