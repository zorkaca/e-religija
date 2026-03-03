namespace EReligija.API.Models;

public class Appointment
{
    public int Id { get; set; }
    public DateTime RequestedDate { get; set; }
    public string RequestedTime { get; set; } = string.Empty;
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public string Notes { get; set; } = string.Empty;
    public string ClergypersonNote { get; set; } = string.Empty;
    public DateTime? AlternativeDate { get; set; }
    public string? AlternativeTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ReligiousObjectId { get; set; }
    public ReligiousObject ReligiousObject { get; set; } = null!;

    public int CeremonyTypeId { get; set; }
    public CeremonyType CeremonyType { get; set; } = null!;
}
