using EReligija.API.Data;
using EReligija.API.DTOs;
using EReligija.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EReligija.API.Controllers;

[ApiController]
[Route("api/religious-objects")]
public class ReligiousObjectsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReligiousObjectsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? religionId, [FromQuery] string? city)
    {
        var query = _db.ReligiousObjects
            .Include(ro => ro.Religion)
            .Include(ro => ro.Clergyperson)
            .Where(ro => ro.IsActive)
            .AsQueryable();

        if (religionId.HasValue)
            query = query.Where(ro => ro.ReligionId == religionId.Value);

        if (!string.IsNullOrEmpty(city))
            query = query.Where(ro => ro.City.Contains(city));

        var objects = await query.OrderBy(ro => ro.Name).ToListAsync();
        return Ok(objects.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var obj = await _db.ReligiousObjects
            .Include(ro => ro.Religion)
            .Include(ro => ro.Clergyperson)
            .FirstOrDefaultAsync(ro => ro.Id == id);

        if (obj == null) return NotFound();
        return Ok(MapToDto(obj));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReligiousObjectDto dto)
    {
        var obj = new ReligiousObject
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

        _db.ReligiousObjects.Add(obj);
        await _db.SaveChangesAsync();

        await _db.Entry(obj).Reference(o => o.Religion).LoadAsync();
        return CreatedAtAction(nameof(GetById), new { id = obj.Id }, MapToDto(obj));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateReligiousObjectDto dto)
    {
        var obj = await _db.ReligiousObjects.FindAsync(id);
        if (obj == null) return NotFound();

        obj.Name = dto.Name;
        obj.Address = dto.Address;
        obj.City = dto.City;
        obj.ObjectType = dto.ObjectType;
        obj.WorkingHours = dto.WorkingHours;
        obj.Description = dto.Description;
        obj.PhoneNumber = dto.PhoneNumber;
        obj.Email = dto.Email;
        obj.ReligionId = dto.ReligionId;
        obj.ClergypersonId = dto.ClergypersonId;

        await _db.SaveChangesAsync();
        return Ok(new { message = "Objekat je ažuriran." });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var obj = await _db.ReligiousObjects.FindAsync(id);
        if (obj == null) return NotFound();

        obj.IsActive = false;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Objekat je deaktiviran." });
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

    private static ReligiousObjectDto MapToDto(ReligiousObject ro) => new()
    {
        Id = ro.Id,
        Name = ro.Name,
        Address = ro.Address,
        City = ro.City,
        ObjectType = ro.ObjectType,
        ObjectTypeLabel = GetObjectTypeLabel(ro.ObjectType),
        WorkingHours = ro.WorkingHours,
        Description = ro.Description,
        PhoneNumber = ro.PhoneNumber,
        Email = ro.Email,
        Latitude = ro.Latitude,
        Longitude = ro.Longitude,
        ReligionId = ro.ReligionId,
        ReligionName = ro.Religion?.Name ?? "",
        ClergypersonId = ro.ClergypersonId,
        ClergypersonName = ro.Clergyperson != null ? $"{ro.Clergyperson.FirstName} {ro.Clergyperson.LastName}" : null
    };
}
