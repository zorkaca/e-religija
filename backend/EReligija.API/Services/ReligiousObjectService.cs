using EReligija.API.DTOs;
using EReligija.API.Models;
using EReligija.API.Repositories;

namespace EReligija.API.Services;

public interface IReligiousObjectService
{
    Task<List<ReligiousObjectDto>> GetAllAsync(int? religionId, string? city);
    Task<ReligiousObjectDto?> GetByIdAsync(int id);
    Task<ReligiousObjectDto> CreateAsync(CreateReligiousObjectDto dto);
    Task<bool> UpdateAsync(int id, CreateReligiousObjectDto dto);
    Task<bool> DeactivateAsync(int id);
}

public class ReligiousObjectService : IReligiousObjectService
{
    private readonly IReligiousObjectRepository _religiousObjectRepository;

    public ReligiousObjectService(IReligiousObjectRepository religiousObjectRepository)
    {
        _religiousObjectRepository = religiousObjectRepository;
    }

    public async Task<List<ReligiousObjectDto>> GetAllAsync(int? religionId, string? city)
    {
        var objects = await _religiousObjectRepository.GetAllAsync(religionId, city);
        return objects.Select(MapToDto).ToList();
    }

    public async Task<ReligiousObjectDto?> GetByIdAsync(int id)
    {
        var religiousObject = await _religiousObjectRepository.GetByIdWithDetailsAsync(id);
        return religiousObject == null ? null : MapToDto(religiousObject);
    }

    public async Task<ReligiousObjectDto> CreateAsync(CreateReligiousObjectDto dto)
    {
        var religiousObject = new ReligiousObject
        {
            Name = dto.Name,
            Address = dto.Address,
            City = dto.City,
            ObjectType = dto.ObjectType,
            WorkingHours = dto.WorkingHours,
            Description = dto.Description,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            ReligionId = dto.ReligionId,
            ClergypersonId = dto.ClergypersonId
        };

        await _religiousObjectRepository.AddAsync(religiousObject);
        await _religiousObjectRepository.SaveChangesAsync();

        var reloaded = await _religiousObjectRepository.GetByIdWithDetailsAsync(religiousObject.Id);
        return MapToDto(reloaded ?? religiousObject);
    }

    public async Task<bool> UpdateAsync(int id, CreateReligiousObjectDto dto)
    {
        var religiousObject = await _religiousObjectRepository.GetByIdForUpdateAsync(id);
        if (religiousObject == null)
        {
            return false;
        }

        religiousObject.Name = dto.Name;
        religiousObject.Address = dto.Address;
        religiousObject.City = dto.City;
        religiousObject.ObjectType = dto.ObjectType;
        religiousObject.WorkingHours = dto.WorkingHours;
        religiousObject.Description = dto.Description;
        religiousObject.PhoneNumber = dto.PhoneNumber;
        religiousObject.Email = dto.Email;
        religiousObject.ReligionId = dto.ReligionId;
        religiousObject.ClergypersonId = dto.ClergypersonId;

        await _religiousObjectRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var religiousObject = await _religiousObjectRepository.GetByIdForUpdateAsync(id);
        if (religiousObject == null)
        {
            return false;
        }

        religiousObject.IsActive = false;
        await _religiousObjectRepository.SaveChangesAsync();
        return true;
    }

    private static string GetObjectTypeLabel(ReligiousObjectType type) => type switch
    {
        ReligiousObjectType.OrthodoxChurch => "Pravoslavna crkva",
        ReligiousObjectType.CatholicChurch => "Katolička crkva",
        ReligiousObjectType.Monastery => "Manastir",
        ReligiousObjectType.Mosque => "Džamija",
        ReligiousObjectType.Mesdzhid => "Mesdžid",
        ReligiousObjectType.Parish => "Župa",
        _ => "Nepoznato"
    };

    private static ReligiousObjectDto MapToDto(ReligiousObject religiousObject) => new()
    {
        Id = religiousObject.Id,
        Name = religiousObject.Name,
        Address = religiousObject.Address,
        City = religiousObject.City,
        ObjectType = religiousObject.ObjectType,
        ObjectTypeLabel = GetObjectTypeLabel(religiousObject.ObjectType),
        WorkingHours = religiousObject.WorkingHours,
        Description = religiousObject.Description,
        PhoneNumber = religiousObject.PhoneNumber,
        Email = religiousObject.Email,
        Latitude = religiousObject.Latitude,
        Longitude = religiousObject.Longitude,
        ReligionId = religiousObject.ReligionId,
        ReligionName = religiousObject.Religion?.Name ?? string.Empty,
        ClergypersonId = religiousObject.ClergypersonId,
        ClergypersonName = religiousObject.Clergyperson != null
            ? $"{religiousObject.Clergyperson.FirstName} {religiousObject.Clergyperson.LastName}"
            : null
    };
}
