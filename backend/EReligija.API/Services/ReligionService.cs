using EReligija.API.DTOs;
using EReligija.API.Models;
using EReligija.API.Repositories;

namespace EReligija.API.Services;

public interface IReligionService
{
    Task<List<ReligionDto>> GetAllAsync();
    Task<ReligionDto?> GetByIdAsync(int id);
    Task<ReligionDto?> GetByCodeAsync(string code);
    Task<List<CeremonyTypeDto>> GetCeremonyTypesAsync(int religionId);
    Task<ReligionDto> CreateAsync(ReligionDto dto);
}

public class ReligionService : IReligionService
{
    private readonly IReligionRepository _religionRepository;

    public ReligionService(IReligionRepository religionRepository)
    {
        _religionRepository = religionRepository;
    }

    public async Task<List<ReligionDto>> GetAllAsync()
    {
        var religions = await _religionRepository.GetAllAsync();
        return religions.Select(MapToDto).ToList();
    }

    public async Task<ReligionDto?> GetByIdAsync(int id)
    {
        var religion = await _religionRepository.GetByIdAsync(id);
        return religion == null ? null : MapToDto(religion);
    }

    public async Task<ReligionDto?> GetByCodeAsync(string code)
    {
        var religion = await _religionRepository.GetByCodeAsync(code);
        return religion == null ? null : MapToDto(religion);
    }

    public async Task<List<CeremonyTypeDto>> GetCeremonyTypesAsync(int religionId)
    {
        var types = await _religionRepository.GetCeremonyTypesAsync(religionId);
        return types.Select(ct => new CeremonyTypeDto
        {
            Id = ct.Id,
            Name = ct.Name,
            Description = ct.Description,
            DurationMinutes = ct.DurationMinutes,
            IconName = ct.IconName,
            ReligionId = ct.ReligionId
        }).ToList();
    }

    public async Task<ReligionDto> CreateAsync(ReligionDto dto)
    {
        var religion = new Religion
        {
            Name = dto.Name,
            Code = dto.Code,
            Description = dto.Description,
            ColorPrimary = dto.ColorPrimary,
            ColorSecondary = dto.ColorSecondary,
            ColorAccent = dto.ColorAccent,
            IconSymbol = dto.IconSymbol,
            BackgroundGradient = dto.BackgroundGradient
        };

        await _religionRepository.AddAsync(religion);
        await _religionRepository.SaveChangesAsync();
        return MapToDto(religion);
    }

    private static ReligionDto MapToDto(Religion religion) => new()
    {
        Id = religion.Id,
        Name = religion.Name,
        Code = religion.Code,
        Description = religion.Description,
        ColorPrimary = religion.ColorPrimary,
        ColorSecondary = religion.ColorSecondary,
        ColorAccent = religion.ColorAccent,
        IconSymbol = religion.IconSymbol,
        BackgroundGradient = religion.BackgroundGradient
    };
}
