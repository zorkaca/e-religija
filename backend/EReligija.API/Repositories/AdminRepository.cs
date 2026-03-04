using EReligija.API.Data;
using EReligija.API.DTOs;
using EReligija.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EReligija.API.Repositories;

public interface IAdminRepository
{
    Task<List<User>> GetUsersAsync(UserRole? role);
    Task<User?> GetUserByIdAsync(int id);
    Task SaveChangesAsync();
    Task<AdminStatsDto> GetStatsAsync();
}

public class AdminRepository : IAdminRepository
{
    private readonly AppDbContext _db;

    public AdminRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<User>> GetUsersAsync(UserRole? role)
    {
        var query = _db.Users
            .Include(u => u.Religion)
            .Include(u => u.ReligiousObject)
            .AsQueryable();

        if (role.HasValue)
        {
            query = query.Where(u => u.Role == role.Value);
        }

        return await query
            .OrderBy(u => u.LastName)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<User?> GetUserByIdAsync(int id)
    {
        return _db.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public Task SaveChangesAsync()
    {
        return _db.SaveChangesAsync();
    }

    public async Task<AdminStatsDto> GetStatsAsync()
    {
        var totalUsers = await _db.Users.CountAsync(u => u.Role == UserRole.User);
        var totalClergy = await _db.Users.CountAsync(u => u.Role == UserRole.Clergy);
        var totalObjects = await _db.ReligiousObjects.CountAsync(ro => ro.IsActive);
        var totalAppointments = await _db.Appointments.CountAsync();
        var pendingAppointments = await _db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Pending);
        var approvedAppointments = await _db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Approved);
        var rejectedAppointments = await _db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Rejected);

        var appointmentsByReligion = await _db.Appointments
            .Select(a => new
            {
                ReligionName = a.ReligiousObject.Religion.Name
            })
            .GroupBy(x => x.ReligionName)
            .Select(g => new AppointmentByReligionDto
            {
                Religion = g.Key ?? "Nepoznato",
                Count = g.Count()
            })
            .ToListAsync();

        return new AdminStatsDto
        {
            TotalUsers = totalUsers,
            TotalClergy = totalClergy,
            TotalObjects = totalObjects,
            TotalAppointments = totalAppointments,
            PendingAppointments = pendingAppointments,
            ApprovedAppointments = approvedAppointments,
            RejectedAppointments = rejectedAppointments,
            AppointmentsByReligion = appointmentsByReligion
        };
    }
}
