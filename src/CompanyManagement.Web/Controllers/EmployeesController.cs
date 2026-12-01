using CompanyManagement.Business.Models;
using CompanyManagement.Business.Services;
using CompanyManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CompanyManagement.Web.Controllers;

[Authorize]
public class EmployeesController : Controller
{
    private readonly IEmployeeService _emps;
    private readonly IDepartmentService _deps;
    public EmployeesController(IEmployeeService e, IDepartmentService d) { _emps = e; _deps = d; }

    private async Task LoadDeps(int? selected = null) =>
        ViewBag.Departments = new SelectList(await _deps.GetAllAsync(), "Id", "Name", selected);

    public async Task<IActionResult> Index(string? search, int? departmentId)
    {
        await LoadDeps(departmentId);
        ViewBag.Search = search;
        return View(await _emps.GetAllAsync(search, departmentId));
    }

    public async Task<IActionResult> Details(int id)
    {
        var e = await _emps.GetAsync(id);
        return e == null ? NotFound() : View(e);
    }

    [Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
    public async Task<IActionResult> Create() { await LoadDeps(); return View("Form", new EmployeeDto()); }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
    public async Task<IActionResult> Create(EmployeeDto dto)
    {
        if (ModelState.IsValid)
        {
            var r = await _emps.CreateAsync(dto);
            if (r.Ok) { TempData["Success"] = "Employee added."; return RedirectToAction(nameof(Index)); }
            ModelState.AddModelError("", r.Error!);
        }
        await LoadDeps(dto.DepartmentId);
        return View("Form", dto);
    }

    [Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await _emps.GetAsync(id);
        if (e == null) return NotFound();
        await LoadDeps(e.DepartmentId);
        return View("Form", e);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
    public async Task<IActionResult> Edit(EmployeeDto dto)
    {
        if (ModelState.IsValid)
        {
            var r = await _emps.UpdateAsync(dto);
            if (r.Ok) { TempData["Success"] = "Employee updated."; return RedirectToAction(nameof(Index)); }
            ModelState.AddModelError("", r.Error!);
        }
        await LoadDeps(dto.DepartmentId);
        return View("Form", dto);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _emps.DeleteAsync(id);
        if (r.Ok) TempData["Success"] = "Employee deleted."; else TempData["Error"] = r.Error;
        return RedirectToAction(nameof(Index));
    }
}
