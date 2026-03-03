using EReligija.API.Models;

namespace EReligija.API.DTOs;

public class CreateAppointmentDto
{
    public int ReligiousObjectId { get; set; }
    public int CeremonyTypeId { get; set; }
    public DateTime RequestedDate { get; set; }
    public string RequestedTime { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

public class AppointmentDto
{
    public int Id { get; set; }
    public DateTime RequestedDate { get; set; }
    public string RequestedTime { get; set; } = string.Empty;
    public AppointmentStatus Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string ClergypersonNote { get; set; } = string.Empty;
    public DateTime? AlternativeDate { get; set; }
    public string? AlternativeTime { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string UserPhone { get; set; } = string.Empty;

    public int ReligiousObjectId { get; set; }
    public string ReligiousObjectName { get; set; } = string.Empty;
    public string ReligiousObjectCity { get; set; } = string.Empty;

    public int CeremonyTypeId { get; set; }
    public string CeremonyTypeName { get; set; } = string.Empty;
    public string CeremonyIcon { get; set; } = string.Empty;
}

public class UpdateAppointmentStatusDto
{
    public AppointmentStatus Status { get; set; }
    public string ClergypersonNote { get; set; } = string.Empty;
    public DateTime? AlternativeDate { get; set; }
    public string? AlternativeTime { get; set; }
}

public class AvailabilityCheckDto
{
    public int ReligiousObjectId { get; set; }
    public DateTime Date { get; set; }
    public string Time { get; set; } = string.Empty;
    public int CeremonyTypeId { get; set; }
}

public class AvailabilityResultDto
{
    public bool IsAvailable { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> SuggestedTimes { get; set; } = new();
}
