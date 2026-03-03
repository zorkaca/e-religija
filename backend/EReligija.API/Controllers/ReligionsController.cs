using EReligija.API.Data;
using EReligija.API.DTOs;
using EReligija.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EReligija.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReligionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReligionsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var religions = await _db.Religions.ToListAsync();
        return Ok(religions.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var religion = await _db.Religions.FindAsync(id);
        if (religion == null) return NotFound();
        return Ok(MapToDto(religion));
    }

    [HttpGet("by-code/{code}")]
    public async Task<IActionResult> GetByCode(string code)
    {
        var religion = await _db.Religions.FirstOrDefaultAsync(r => r.Code == code);
        if (religion == null) return NotFound();
        return Ok(MapToDto(religion));
    }

    [HttpGet("{id}/ceremony-types")]
    public async Task<IActionResult> GetCeremonyTypes(int id)
    {
        var types = await _db.CeremonyTypes
            .Where(ct => ct.ReligionId == id)
            .ToListAsync();

        return Ok(types.Select(ct => new CeremonyTypeDto
        {
            Id = ct.Id,
            Name = ct.Name,
            Description = ct.Description,
            DurationMinutes = ct.DurationMinutes,
            IconName = ct.IconName,
            ReligionId = ct.ReligionId
        }));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ReligionDto dto)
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
        _db.Religions.Add(religion);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = religion.Id }, MapToDto(religion));
    }

    private static ReligionDto MapToDto(Religion r) => new()
    {
        Id = r.Id,
        Name = r.Name,
        Code = r.Code,
        Description = r.Description,
        ColorPrimary = r.ColorPrimary,
        ColorSecondary = r.ColorSecondary,
        ColorAccent = r.ColorAccent,
        IconSymbol = r.IconSymbol,
        BackgroundGradient = r.BackgroundGradient
    };
}
