using EReligija.API.DTOs;
using EReligija.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EReligija.API.Controllers;

[ApiController]
[Route("api/religious-objects")]
public class ReligiousObjectsController : ControllerBase
{
    private readonly IReligiousObjectService _religiousObjectService;

    public ReligiousObjectsController(IReligiousObjectService religiousObjectService)
    {
        _religiousObjectService = religiousObjectService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? religionId, [FromQuery] string? city)
    {
        var objects = await _religiousObjectService.GetAllAsync(religionId, city);
        return Ok(objects);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var religiousObject = await _religiousObjectService.GetByIdAsync(id);
        if (religiousObject == null) return NotFound();
        return Ok(religiousObject);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReligiousObjectDto dto)
    {
        var religiousObject = await _religiousObjectService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = religiousObject.Id }, religiousObject);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateReligiousObjectDto dto)
    {
        var updated = await _religiousObjectService.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return Ok(new { message = "Objekat je ažuriran." });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deactivated = await _religiousObjectService.DeactivateAsync(id);
        if (!deactivated) return NotFound();
        return Ok(new { message = "Objekat je deaktiviran." });
    }
}
