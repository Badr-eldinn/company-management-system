using CompanyManagement.Business.Services;
using CompanyManagement.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Web.Controllers.Api;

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
