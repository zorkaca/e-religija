using EReligija.API.Data;
using EReligija.API.DTOs;
using EReligija.API.Helpers;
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
    private readonly IEmailNotificationService _emailNotificationService;

    public AppointmentService(AppDbContext db, IEmailNotificationService emailNotificationService)
    {
        _db = db;
        _emailNotificationService = emailNotificationService;
    }

    public async Task<AppointmentDto> CreateAsync(int userId, CreateAppointmentDto dto)
    {
        var religiousObject = await _db.ReligiousObjects
            .Include(ro => ro.Clergyperson)
            .FirstOrDefaultAsync(ro => ro.Id == dto.ReligiousObjectId && ro.IsActive);

        if (religiousObject == null)
        {
            throw new InvalidOperationException("Vjerski objekat nije pronađen ili nije aktivan.");
        }

        var ceremonyType = await _db.CeremonyTypes.FindAsync(dto.CeremonyTypeId);
        if (ceremonyType == null)
        {
            throw new InvalidOperationException("Tip obreda nije pronađen.");
        }

        var availability = await CheckAvailabilityAsync(new AvailabilityCheckDto
        {
            ReligiousObjectId = dto.ReligiousObjectId,
            CeremonyTypeId = dto.CeremonyTypeId,
            Date = dto.RequestedDate,
            Time = dto.RequestedTime
        });

        if (!availability.IsAvailable)
        {
            throw new InvalidOperationException(availability.Message);
        }

        var requester = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("Korisnik nije pronađen.");

        var appointment = new Appointment
        {
            UserId = userId,
            ReligiousObjectId = dto.ReligiousObjectId,
            CeremonyTypeId = dto.CeremonyTypeId,
            RequestedDate = dto.RequestedDate,
            RequestedTime = dto.RequestedTime,
            Notes = dto.Notes ?? string.Empty,
            Status = AppointmentStatus.Pending
        };

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();

        await _emailNotificationService.SendNewAppointmentNotificationAsync(
            appointment,
            requester,
            religiousObject,
            ceremonyType);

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
        {
            return new AvailabilityResultDto { IsAvailable = false, Message = "Tip obreda nije pronađen." };
        }

        var religiousObject = await _db.ReligiousObjects
            .AsNoTracking()
            .FirstOrDefaultAsync(ro => ro.Id == dto.ReligiousObjectId && ro.IsActive);

        if (religiousObject == null)
        {
            return new AvailabilityResultDto { IsAvailable = false, Message = "Vjerski objekat nije pronađen ili nije aktivan." };
        }

        if (!SchedulingHelper.TryParseTime(dto.Time, out var requestedStart))
        {
            return new AvailabilityResultDto { IsAvailable = false, Message = "Termin nije u ispravnom formatu." };
        }

        if (!SchedulingHelper.IsWithinWorkingHours(dto.Time, religiousObject.WorkingHours))
        {
            var workingHoursSlots = SchedulingHelper.ResolveTimeSlots(religiousObject.WorkingHours);
            return new AvailabilityResultDto
            {
                IsAvailable = false,
                Message = $"Termin je izvan radnog vremena objekta ({religiousObject.WorkingHours}).",
                SuggestedTimes = workingHoursSlots.Take(3).ToList()
            };
        }

        var dayAppointments = await _db.Appointments
            .Include(a => a.CeremonyType)
            .Where(a =>
                a.ReligiousObjectId == dto.ReligiousObjectId &&
                a.RequestedDate.Date == dto.Date.Date &&
                (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Approved))
            .ToListAsync();

        var hasConflict = dayAppointments.Any(existing =>
            SchedulingHelper.TryParseTime(existing.RequestedTime, out var existingStart)
            && SchedulingHelper.HasOverlap(
                requestedStart,
                ceremonyType.DurationMinutes,
                existingStart,
                existing.CeremonyType.DurationMinutes));

        if (!hasConflict)
        {
            return new AvailabilityResultDto
            {
                IsAvailable = true,
                Message = "Termin je slobodan."
            };
        }

        var allSlots = SchedulingHelper.ResolveTimeSlots(religiousObject.WorkingHours);
        var suggested = allSlots
            .Where(slot =>
            {
                if (!SchedulingHelper.TryParseTime(slot, out var slotStart))
                {
                    return false;
                }

                return dayAppointments.All(existing =>
                    !SchedulingHelper.TryParseTime(existing.RequestedTime, out var existingStart)
                    || !SchedulingHelper.HasOverlap(
                        slotStart,
                        ceremonyType.DurationMinutes,
                        existingStart,
                        existing.CeremonyType.DurationMinutes));
            })
            .Take(3)
            .ToList();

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
        {
            query = query.Where(a => a.Status == status.Value);
        }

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
