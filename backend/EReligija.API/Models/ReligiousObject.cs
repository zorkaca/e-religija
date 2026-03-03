namespace EReligija.API.Models;

public class ReligiousObject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public ReligiousObjectType ObjectType { get; set; }
    public string WorkingHours { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool IsActive { get; set; } = true;

    public int ReligionId { get; set; }
    public Religion Religion { get; set; } = null!;

    public int? ClergypersonId { get; set; }
    public User? Clergyperson { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
