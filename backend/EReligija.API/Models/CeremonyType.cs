namespace EReligija.API.Models;

public class CeremonyType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; } = 60;
    public string IconName { get; set; } = string.Empty;

    public int ReligionId { get; set; }
    public Religion Religion { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
