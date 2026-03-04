using EReligija.API.DTOs;
using EReligija.API.Models;
using EReligija.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EReligija.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers([FromQuery] UserRole? role)
    {
        var users = await _adminService.GetAllUsersAsync(role);
        return Ok(users);
    }

    [HttpPut("users/{id}/role")]
    public async Task<IActionResult> UpdateUserRole(int id, [FromBody] UpdateUserRoleDto dto)
    {
        var updated = await _adminService.UpdateUserRoleAsync(id, dto);
        if (!updated) return NotFound();

        return Ok(new { message = "Uloga korisnika je ažurirana." });
    }

    [HttpPut("users/{id}/toggle-active")]
    public async Task<IActionResult> ToggleUserActive(int id)
    {
        var result = await _adminService.ToggleUserActiveAsync(id);
        if (!result.Found) return NotFound();

        return Ok(new
        {
            isActive = result.IsActive,
            message = result.IsActive ? "Korisnik aktiviran." : "Korisnik deaktiviran."
        });
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _adminService.GetStatsAsync();
        return Ok(stats);
    }
}
