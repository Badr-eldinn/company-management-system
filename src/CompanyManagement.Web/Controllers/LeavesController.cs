using System.Security.Claims;
using CompanyManagement.Business.Models;
using CompanyManagement.Business.Services;
using CompanyManagement.Data;
using CompanyManagement.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CompanyManagement.Web.Controllers;

[Authorize]
public class LeavesController : Controller
{
    private readonly ILeaveService _leaves;
    private readonly IEmployeeService _emps;
    public LeavesController(ILeaveService l, IEmployeeService e) { _leaves = l; _emps = e; }

    private bool IsReviewer => User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Manager);
    private async Task<EmployeeDto?> Me() => await _emps.GetByEmailAsync(User.FindFirstValue(ClaimTypes.Email) ?? User.Identity!.Name ?? "");

    public async Task<IActionResult> Index(LeaveStatus? status)
    {
        int? empId = null;
        if (!IsReviewer) empId = (await Me())?.Id ?? -1; // plain employees only see their own requests
        ViewBag.Status = status;
        ViewBag.CanReview = IsReviewer;
        return View(await _leaves.GetAllAsync(status, empId));
    }

    public async Task<IActionResult> Create()
    {
        var dto = new LeaveRequestDto();
        if (!IsReviewer)
        {
            var me = await Me();
            if (me == null) { TempData["Error"] = "Your account is not linked to an employee record yet. Ask HR to add you."; return RedirectToAction(nameof(Index)); }
            dto.EmployeeId = me.Id;
        }
        await Load();
        return View(dto);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LeaveRequestDto dto)
    {
        if (!IsReviewer) dto.EmployeeId = (await Me())?.Id ?? 0;
        if (dto.EmployeeId == 0) ModelState.AddModelError("EmployeeId", "Choose an employee");
        if (ModelState.IsValid)
        {
            var r = await _leaves.SubmitAsync(dto);
            if (r.Ok) { TempData["Success"] = "Leave request submitted."; return RedirectToAction(nameof(Index)); }
            ModelState.AddModelError("", r.Error!);
        }
        await Load();
        return View(dto);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
    public async Task<IActionResult> Review(int id, bool approve, string? note)
    {
        var reviewer = User.FindFirstValue(ClaimTypes.Name) ?? User.Identity!.Name!;
        var r = await _leaves.ReviewAsync(id, approve, reviewer, note);
        if (r.Ok) TempData["Success"] = approve ? "Request approved." : "Request rejected."; else TempData["Error"] = r.Error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var r = await _leaves.CancelAsync(id);
        if (r.Ok) TempData["Success"] = "Request cancelled."; else TempData["Error"] = r.Error;
        return RedirectToAction(nameof(Index));
    }

    private async Task Load() =>
        ViewBag.Employees = new SelectList(await _emps.GetAllAsync(null, null), "Id", "FullName");
}
