using EReligija.API.Data;
using EReligija.API.DTOs;
using EReligija.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EReligija.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers([FromQuery] UserRole? role)
    {
        var query = _db.Users
            .Include(u => u.Religion)
            .Include(u => u.ReligiousObject)
            .AsQueryable();

        if (role.HasValue)
            query = query.Where(u => u.Role == role.Value);

        var users = await query.OrderBy(u => u.LastName).ToListAsync();
        return Ok(users.Select(u => new AdminUserDto
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email,
            PhoneNumber = u.PhoneNumber,
            Role = u.Role,
            RoleLabel = u.Role switch
            {
                UserRole.User => "Korisnik",
                UserRole.Clergy => "Svešteno lice",
                UserRole.Admin => "Administrator",
                _ => "Nepoznato"
            },
            ReligionId = u.ReligionId,
            ReligionName = u.Religion?.Name,
            ReligiousObjectId = u.ReligiousObjectId,
            ReligiousObjectName = u.ReligiousObject?.Name,
            CreatedAt = u.CreatedAt,
            IsActive = u.IsActive
        }));
    }

    [HttpPut("users/{id}/role")]
    public async Task<IActionResult> UpdateUserRole(int id, [FromBody] UpdateUserRoleDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.Role = dto.Role;
        user.ReligiousObjectId = dto.ReligiousObjectId;
        await _db.SaveChangesAsync();

        return Ok(new { message = "Uloga korisnika je ažurirana." });
    }

    [HttpPut("users/{id}/toggle-active")]
    public async Task<IActionResult> ToggleUserActive(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();

        return Ok(new { isActive = user.IsActive, message = user.IsActive ? "Korisnik aktiviran." : "Korisnik deaktiviran." });
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var totalUsers = await _db.Users.CountAsync(u => u.Role == UserRole.User);
        var totalClergy = await _db.Users.CountAsync(u => u.Role == UserRole.Clergy);
        var totalObjects = await _db.ReligiousObjects.CountAsync(ro => ro.IsActive);
        var totalAppointments = await _db.Appointments.CountAsync();
        var pendingAppointments = await _db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Pending);
        var approvedAppointments = await _db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Approved);
        var rejectedAppointments = await _db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Rejected);

        var appointmentsByReligion = await _db.Appointments
            .Include(a => a.ReligiousObject)
            .ThenInclude(ro => ro.Religion)
            .GroupBy(a => a.ReligiousObject.Religion.Name)
            .Select(g => new { Religion = g.Key, Count = g.Count() })
            .ToListAsync();

        return Ok(new
        {
            totalUsers,
            totalClergy,
            totalObjects,
            totalAppointments,
            pendingAppointments,
            approvedAppointments,
            rejectedAppointments,
            appointmentsByReligion
        });
    }
}
