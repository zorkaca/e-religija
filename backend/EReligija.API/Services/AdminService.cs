using EReligija.API.DTOs;
using EReligija.API.Models;
using EReligija.API.Repositories;

namespace EReligija.API.Services;

public interface IAdminService
{
    Task<List<AdminUserDto>> GetAllUsersAsync(UserRole? role);
    Task<bool> UpdateUserRoleAsync(int id, UpdateUserRoleDto dto);
    Task<(bool Found, bool IsActive)> ToggleUserActiveAsync(int id);
    Task<AdminStatsDto> GetStatsAsync();
}

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;

    public AdminService(IAdminRepository adminRepository)
    {
        _adminRepository = adminRepository;
    }

    public async Task<List<AdminUserDto>> GetAllUsersAsync(UserRole? role)
    {
        var users = await _adminRepository.GetUsersAsync(role);
        return users.Select(MapToDto).ToList();
    }

    public async Task<bool> UpdateUserRoleAsync(int id, UpdateUserRoleDto dto)
    {
        var user = await _adminRepository.GetUserByIdAsync(id);
        if (user == null)
        {
            return false;
        }

        user.Role = dto.Role;
        user.ReligiousObjectId = dto.ReligiousObjectId;
        await _adminRepository.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Found, bool IsActive)> ToggleUserActiveAsync(int id)
    {
        var user = await _adminRepository.GetUserByIdAsync(id);
        if (user == null)
        {
            return (false, false);
        }

        user.IsActive = !user.IsActive;
        await _adminRepository.SaveChangesAsync();
        return (true, user.IsActive);
    }

    public Task<AdminStatsDto> GetStatsAsync()
    {
        return _adminRepository.GetStatsAsync();
    }

    private static AdminUserDto MapToDto(User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        PhoneNumber = user.PhoneNumber,
        Role = user.Role,
        RoleLabel = user.Role switch
        {
            UserRole.User => "Korisnik",
            UserRole.Clergy => "Svešteno lice",
            UserRole.Admin => "Administrator",
            _ => "Nepoznato"
        },
        ReligionId = user.ReligionId,
        ReligionName = user.Religion?.Name,
        ReligiousObjectId = user.ReligiousObjectId,
        ReligiousObjectName = user.ReligiousObject?.Name,
        CreatedAt = user.CreatedAt,
        IsActive = user.IsActive
    };
}
