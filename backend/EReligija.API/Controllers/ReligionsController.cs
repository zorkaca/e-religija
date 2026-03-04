using EReligija.API.DTOs;
using EReligija.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EReligija.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReligionsController : ControllerBase
{
    private readonly IReligionService _religionService;

    public ReligionsController(IReligionService religionService)
    {
        _religionService = religionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var religions = await _religionService.GetAllAsync();
        return Ok(religions);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var religion = await _religionService.GetByIdAsync(id);
        if (religion == null) return NotFound();
        return Ok(religion);
    }

    [HttpGet("by-code/{code}")]
    public async Task<IActionResult> GetByCode(string code)
    {
        var religion = await _religionService.GetByCodeAsync(code);
        if (religion == null) return NotFound();
        return Ok(religion);
    }

    [HttpGet("{id}/ceremony-types")]
    public async Task<IActionResult> GetCeremonyTypes(int id)
    {
        var types = await _religionService.GetCeremonyTypesAsync(id);
        return Ok(types);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ReligionDto dto)
    {
        var religion = await _religionService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = religion.Id }, religion);
    }
}
