using EReligija.API.Data;
using EReligija.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EReligija.API.Repositories;

public interface IReligionRepository
{
    Task<List<Religion>> GetAllAsync();
    Task<Religion?> GetByIdAsync(int id);
    Task<Religion?> GetByCodeAsync(string code);
    Task<List<CeremonyType>> GetCeremonyTypesAsync(int religionId);
    Task AddAsync(Religion religion);
    Task SaveChangesAsync();
}

public class ReligionRepository : IReligionRepository
{
    private readonly AppDbContext _db;

    public ReligionRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Religion>> GetAllAsync()
    {
        return _db.Religions
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<Religion?> GetByIdAsync(int id)
    {
        return _db.Religions
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public Task<Religion?> GetByCodeAsync(string code)
    {
        return _db.Religions
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Code == code);
    }

    public Task<List<CeremonyType>> GetCeremonyTypesAsync(int religionId)
    {
        return _db.CeremonyTypes
            .Where(ct => ct.ReligionId == religionId)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task AddAsync(Religion religion)
    {
        return _db.Religions.AddAsync(religion).AsTask();
    }

    public Task SaveChangesAsync()
    {
        return _db.SaveChangesAsync();
    }
}
