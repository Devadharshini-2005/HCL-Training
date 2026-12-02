using DoctorCare.Data;
using DoctorCare.DTOs.Availability;
using DoctorCare.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorCare.Controllers;

[ApiController]
[Route("api/doctors/{doctorId:int}/availability")]
public class AvailabilityController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetDoctorSlots(int doctorId, [FromQuery] DateTime? date)
    {
        if (!await db.Doctors.AnyAsync(d => d.Id == doctorId && d.IsActive)) return NotFound(new { message = "Doctor not found." });
        var query = db.Availabilities.Where(a => a.DoctorId == doctorId && !a.IsBooked && a.SlotStart > DateTime.UtcNow);
        if (date.HasValue) query = query.Where(a => a.SlotStart.Date == date.Value.Date);
        return Ok(await query.OrderBy(a => a.SlotStart).ToListAsync());
    }
    [HttpPost]
    public async Task<IActionResult> CreateSlot(int doctorId, AvailabilityCreateRequest request)
    {
        if (!await db.Doctors.AnyAsync(d => d.Id == doctorId && d.IsActive)) return NotFound(new { message = "Doctor not found." });
        if (request.SlotStart <= DateTime.UtcNow || request.SlotEnd <= request.SlotStart) return BadRequest(new { message = "Slot times must be in the future and end after start." });
        var slot = new Availability { DoctorId = doctorId, SlotStart = request.SlotStart, SlotEnd = request.SlotEnd };
        db.Availabilities.Add(slot);
        await db.SaveChangesAsync();
        return Ok(slot);
    }
    [HttpDelete("{slotId:int}")]
    public async Task<IActionResult> DeleteSlot(int doctorId, int slotId)
    {
        var slot = await db.Availabilities.FirstOrDefaultAsync(a => a.Id == slotId && a.DoctorId == doctorId);
        if (slot is null) return NotFound();
        if (slot.IsBooked) return Conflict(new { message = "Booked slots cannot be deleted." });
        db.Availabilities.Remove(slot); await db.SaveChangesAsync(); return NoContent();
    }
}
