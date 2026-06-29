using EReligija.API.DTOs;
using EReligija.API.Models;
using EReligija.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EReligija.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _appointmentService.CreateAsync(userId, dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMy()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var appointments = await _appointmentService.GetUserAppointmentsAsync(userId);
        return Ok(appointments);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var appointment = await _appointmentService.GetByIdAsync(id);
        if (appointment == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role);

        if (role == "User" && appointment.UserId != userId)
            return Forbid();

        return Ok(appointment);
    }

    [HttpPost("check-availability")]
    [AllowAnonymous]
    public async Task<IActionResult> CheckAvailability([FromBody] AvailabilityCheckDto dto)
    {
        var result = await _appointmentService.CheckAvailabilityAsync(dto);
        return Ok(result);
    }

    [HttpGet("object/{objectId}")]
    [Authorize(Roles = "Clergy,Admin")]
    public async Task<IActionResult> GetByObject(int objectId)
    {
        var appointments = await _appointmentService.GetObjectAppointmentsAsync(objectId);
        return Ok(appointments);
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Clergy,Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateAppointmentStatusDto dto)
    {
        var appointment = await _appointmentService.GetByIdAsync(id);
        if (appointment == null) return NotFound();

        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role == "Clergy")
        {
            var objectIdClaim = User.FindFirstValue("ReligiousObjectId");
            if (!string.IsNullOrEmpty(objectIdClaim) && int.Parse(objectIdClaim) != appointment.ReligiousObjectId)
                return Forbid();
        }

        var updated = await _appointmentService.UpdateStatusAsync(id, dto);
        return Ok(updated);
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll([FromQuery] AppointmentStatus? status)
    {
        var appointments = await _appointmentService.GetAllAsync(status);
        return Ok(appointments);
    }
}
