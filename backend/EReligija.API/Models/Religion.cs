namespace EReligija.API.Models;

public class Religion
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ColorPrimary { get; set; } = string.Empty;
    public string ColorSecondary { get; set; } = string.Empty;
    public string ColorAccent { get; set; } = string.Empty;
    public string IconSymbol { get; set; } = string.Empty;
    public string BackgroundGradient { get; set; } = string.Empty;

    public ICollection<ReligiousObject> ReligiousObjects { get; set; } = new List<ReligiousObject>();
    public ICollection<CeremonyType> CeremonyTypes { get; set; } = new List<CeremonyType>();
    public ICollection<User> Users { get; set; } = new List<User>();
}
