using DoctorCare.Data;
using DoctorCare.DTOs.Doctor;
using DoctorCare.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorCare.Controllers;

[ApiController]
[Route("api/doctors")]
public class DoctorsController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? specialtyId)
    {
        var query = db.Doctors.Include(d => d.Specialty).Where(d => d.IsActive);
        if (specialtyId.HasValue) query = query.Where(d => d.SpecialtyId == specialtyId.Value);
        return Ok(await query.OrderBy(d => d.FullName).ToListAsync());
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var doctor = await db.Doctors.Include(d => d.Specialty).FirstOrDefaultAsync(d => d.Id == id);
        return doctor is null ? NotFound() : Ok(doctor);
    }
    [HttpPost]
    public async Task<IActionResult> Create(DoctorCreateRequest request)
    {
        if (!await db.Specialties.AnyAsync(s => s.Id == request.SpecialtyId)) return BadRequest(new { message = "Invalid specialty." });
        if (await db.Doctors.AnyAsync(d => d.Email == request.Email)) return Conflict(new { message = "Doctor email already exists." });
        var doctor = new Doctor
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Phone = request.Phone,
            Qualification = request.Qualification,
            ExperienceYears = request.ExperienceYears,
            ConsultationFee = request.ConsultationFee,
            SpecialtyId = request.SpecialtyId
        };
        db.Doctors.Add(doctor); await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = doctor.Id }, doctor);
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DoctorCreateRequest request)
    {
        var doctor = await db.Doctors.FindAsync(id); if (doctor is null) return NotFound();
        if (!await db.Specialties.AnyAsync(s => s.Id == request.SpecialtyId)) return BadRequest(new { message = "Invalid specialty." });
        doctor.FullName = request.FullName.Trim(); doctor.Email = request.Email.Trim().ToLowerInvariant(); doctor.Phone = request.Phone;
        doctor.Qualification = request.Qualification; doctor.ExperienceYears = request.ExperienceYears; doctor.ConsultationFee = request.ConsultationFee; doctor.SpecialtyId = request.SpecialtyId;
        await db.SaveChangesAsync(); return Ok(doctor);
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await db.Doctors.FindAsync(id); if (doctor is null) return NotFound();
        doctor.IsActive = false; await db.SaveChangesAsync(); return NoContent();
    }
}
