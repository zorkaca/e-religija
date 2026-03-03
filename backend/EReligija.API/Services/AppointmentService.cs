using EReligija.API.Data;
using EReligija.API.DTOs;
using EReligija.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EReligija.API.Services;

public interface IAppointmentService
{
    Task<AppointmentDto> CreateAsync(int userId, CreateAppointmentDto dto);
    Task<List<AppointmentDto>> GetUserAppointmentsAsync(int userId);
    Task<List<AppointmentDto>> GetObjectAppointmentsAsync(int objectId);
    Task<AppointmentDto?> GetByIdAsync(int id);
    Task<AppointmentDto?> UpdateStatusAsync(int id, UpdateAppointmentStatusDto dto);
    Task<AvailabilityResultDto> CheckAvailabilityAsync(AvailabilityCheckDto dto);
    Task<List<AppointmentDto>> GetAllAsync(AppointmentStatus? status = null);
}

public class AppointmentService : IAppointmentService
{
    private readonly AppDbContext _db;

    public AppointmentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AppointmentDto> CreateAsync(int userId, CreateAppointmentDto dto)
    {
        var appointment = new Appointment
        {
            UserId = userId,
            ReligiousObjectId = dto.ReligiousObjectId,
            CeremonyTypeId = dto.CeremonyTypeId,
            RequestedDate = dto.RequestedDate,
            RequestedTime = dto.RequestedTime,
            Notes = dto.Notes,
            Status = AppointmentStatus.Pending
        };

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();

        return await GetByIdAsync(appointment.Id) ?? throw new Exception("Failed to retrieve appointment");
    }

    public async Task<List<AppointmentDto>> GetUserAppointmentsAsync(int userId)
    {
        var appointments = await _db.Appointments
            .Include(a => a.User)
            .Include(a => a.ReligiousObject)
            .Include(a => a.CeremonyType)
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return appointments.Select(MapToDto).ToList();
    }

    public async Task<List<AppointmentDto>> GetObjectAppointmentsAsync(int objectId)
    {
        var appointments = await _db.Appointments
            .Include(a => a.User)
            .Include(a => a.ReligiousObject)
            .Include(a => a.CeremonyType)
            .Where(a => a.ReligiousObjectId == objectId)
            .OrderByDescending(a => a.RequestedDate)
            .ToListAsync();

        return appointments.Select(MapToDto).ToList();
    }

    public async Task<AppointmentDto?> GetByIdAsync(int id)
    {
        var appointment = await _db.Appointments
            .Include(a => a.User)
            .Include(a => a.ReligiousObject)
            .Include(a => a.CeremonyType)
            .FirstOrDefaultAsync(a => a.Id == id);

        return appointment == null ? null : MapToDto(appointment);
    }

    public async Task<AppointmentDto?> UpdateStatusAsync(int id, UpdateAppointmentStatusDto dto)
    {
        var appointment = await _db.Appointments.FindAsync(id);
        if (appointment == null) return null;

        appointment.Status = dto.Status;
        appointment.ClergypersonNote = dto.ClergypersonNote;
        appointment.AlternativeDate = dto.AlternativeDate;
        appointment.AlternativeTime = dto.AlternativeTime;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<AvailabilityResultDto> CheckAvailabilityAsync(AvailabilityCheckDto dto)
    {
        var ceremonyType = await _db.CeremonyTypes.FindAsync(dto.CeremonyTypeId);
        if (ceremonyType == null)
            return new AvailabilityResultDto { IsAvailable = false, Message = "Tip obreda nije pronađen." };

        var conflicts = await _db.Appointments
            .Where(a =>
                a.ReligiousObjectId == dto.ReligiousObjectId &&
                a.RequestedDate.Date == dto.Date.Date &&
                a.RequestedTime == dto.Time &&
                (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Approved))
            .AnyAsync();

        if (!conflicts)
        {
            return new AvailabilityResultDto
            {
                IsAvailable = true,
                Message = "Termin je slobodan."
            };
        }

        var bookedTimes = await _db.Appointments
            .Where(a =>
                a.ReligiousObjectId == dto.ReligiousObjectId &&
                a.RequestedDate.Date == dto.Date.Date &&
                (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Approved))
            .Select(a => a.RequestedTime)
            .ToListAsync();

        var allSlots = new List<string> { "08:00", "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00" };
        var suggested = allSlots.Where(t => !bookedTimes.Contains(t)).Take(3).ToList();

        return new AvailabilityResultDto
        {
            IsAvailable = false,
            Message = "Termin nije slobodan. Predlažemo alternativne termine:",
            SuggestedTimes = suggested
        };
    }

    public async Task<List<AppointmentDto>> GetAllAsync(AppointmentStatus? status = null)
    {
        var query = _db.Appointments
            .Include(a => a.User)
            .Include(a => a.ReligiousObject)
            .Include(a => a.CeremonyType)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        var appointments = await query.OrderByDescending(a => a.CreatedAt).ToListAsync();
        return appointments.Select(MapToDto).ToList();
    }

    private static AppointmentDto MapToDto(Appointment a) => new()
    {
        Id = a.Id,
        RequestedDate = a.RequestedDate,
        RequestedTime = a.RequestedTime,
        Status = a.Status,
        StatusLabel = a.Status switch
        {
            AppointmentStatus.Pending => "Na čekanju",
            AppointmentStatus.Approved => "Odobreno",
            AppointmentStatus.Rejected => "Odbijeno",
            _ => "Nepoznato"
        },
        Notes = a.Notes,
        ClergypersonNote = a.ClergypersonNote,
        AlternativeDate = a.AlternativeDate,
        AlternativeTime = a.AlternativeTime,
        CreatedAt = a.CreatedAt,
        UpdatedAt = a.UpdatedAt,
        UserId = a.UserId,
        UserFullName = $"{a.User.FirstName} {a.User.LastName}",
        UserEmail = a.User.Email,
        UserPhone = a.User.PhoneNumber,
        ReligiousObjectId = a.ReligiousObjectId,
        ReligiousObjectName = a.ReligiousObject.Name,
        ReligiousObjectCity = a.ReligiousObject.City,
        CeremonyTypeId = a.CeremonyTypeId,
        CeremonyTypeName = a.CeremonyType.Name,
        CeremonyIcon = a.CeremonyType.IconName
    };
}
