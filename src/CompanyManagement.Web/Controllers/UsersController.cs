using CompanyManagement.Data;
using CompanyManagement.Data.Entities;
using CompanyManagement.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class UsersController : Controller
{
    private readonly UserManager<AppUser> _users;
    public UsersController(UserManager<AppUser> u) => _users = u;

    public async Task<IActionResult> Index()
    {
        var list = new List<UserRowVm>();
        foreach (var u in await _users.Users.OrderBy(u => u.Email).ToListAsync())
            list.Add(new UserRowVm { Id = u.Id, FullName = u.FullName, Email = u.Email!, Role = (await _users.GetRolesAsync(u)).FirstOrDefault() ?? "-" });
        return View(list);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetRole(string id, string role)
    {
        var u = await _users.FindByIdAsync(id);
        if (u == null || !Roles.All.Contains(role)) return NotFound();
        if (u.UserName == User.Identity!.Name) { TempData["Error"] = "You cannot change your own role."; return RedirectToAction(nameof(Index)); }
        await _users.RemoveFromRolesAsync(u, await _users.GetRolesAsync(u));
        await _users.AddToRoleAsync(u, role);
        TempData["Success"] = $"{u.FullName} is now {role}.";
        return RedirectToAction(nameof(Index));
    }
}
