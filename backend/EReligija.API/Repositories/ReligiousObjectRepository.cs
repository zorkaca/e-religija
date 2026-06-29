using EReligija.API.Data;
using EReligija.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EReligija.API.Repositories;

public interface IReligiousObjectRepository
{
    Task<List<ReligiousObject>> GetAllAsync(int? religionId, string? city);
    Task<ReligiousObject?> GetByIdWithDetailsAsync(int id);
    Task<ReligiousObject?> GetByIdForUpdateAsync(int id);
    Task AddAsync(ReligiousObject religiousObject);
    Task SaveChangesAsync();
}

public class ReligiousObjectRepository : IReligiousObjectRepository
{
    private readonly AppDbContext _db;

    public ReligiousObjectRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ReligiousObject>> GetAllAsync(int? religionId, string? city)
    {
        var query = _db.ReligiousObjects
            .Include(ro => ro.Religion)
            .Include(ro => ro.Clergyperson)
            .Where(ro => ro.IsActive)
            .AsQueryable();

        if (religionId.HasValue)
        {
            query = query.Where(ro => ro.ReligionId == religionId.Value);
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(ro => ro.City.Contains(city));
        }

        return await query
            .OrderBy(ro => ro.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<ReligiousObject?> GetByIdWithDetailsAsync(int id)
    {
        return _db.ReligiousObjects
            .Include(ro => ro.Religion)
            .Include(ro => ro.Clergyperson)
            .AsNoTracking()
            .FirstOrDefaultAsync(ro => ro.Id == id && ro.IsActive);
    }

    public Task<ReligiousObject?> GetByIdForUpdateAsync(int id)
    {
        return _db.ReligiousObjects.FirstOrDefaultAsync(ro => ro.Id == id);
    }

    public Task AddAsync(ReligiousObject religiousObject)
    {
        return _db.ReligiousObjects.AddAsync(religiousObject).AsTask();
    }

    public Task SaveChangesAsync()
    {
        return _db.SaveChangesAsync();
    }
}
