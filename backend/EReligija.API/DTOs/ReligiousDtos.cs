using EReligija.API.Models;

namespace EReligija.API.DTOs;

public class ReligionDto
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
}

public class ReligiousObjectDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public ReligiousObjectType ObjectType { get; set; }
    public string ObjectTypeLabel { get; set; } = string.Empty;
    public string WorkingHours { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int ReligionId { get; set; }
    public string ReligionName { get; set; } = string.Empty;
    public int? ClergypersonId { get; set; }
    public string? ClergypersonName { get; set; }
}

public class CreateReligiousObjectDto
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public ReligiousObjectType ObjectType { get; set; }
    public string WorkingHours { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int ReligionId { get; set; }
    public int? ClergypersonId { get; set; }
}

public class CeremonyTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string IconName { get; set; } = string.Empty;
    public int ReligionId { get; set; }
    public string ReligionName { get; set; } = string.Empty;
}

public class AdminUserDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string RoleLabel { get; set; } = string.Empty;
    public int? ReligionId { get; set; }
    public string? ReligionName { get; set; }
    public int? ReligiousObjectId { get; set; }
    public string? ReligiousObjectName { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateUserRoleDto
{
    public UserRole Role { get; set; }
    public int? ReligiousObjectId { get; set; }
}
