using DoctorCare.Data;
using DoctorCare.DTOs.Specialty;
using DoctorCare.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorCare.Controllers;

[ApiController]
[Route("api/specialties")]
public class SpecialtiesController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await db.Specialties
            .Include(s => s.Doctors)
            .OrderBy(s => s.Name)
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await db.Specialties
            .Include(s => s.Doctors)
            .FirstOrDefaultAsync(s => s.Id == id);

        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(SpecialtyRequest request)
    {
        if (await db.Specialties.AnyAsync(s => s.Name == request.Name))
            return Conflict(new { message = "Specialty already exists." });

        var entity = new Specialty
        {
            Name = request.Name.Trim(),
            Description = request.Description
        };

        db.Specialties.Add(entity);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SpecialtyRequest request)
    {
        var item = await db.Specialties.FindAsync(id);

        if (item is null)
            return NotFound();

        item.Name = request.Name.Trim();
        item.Description = request.Description;

        await db.SaveChangesAsync();

        return Ok(item);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Specialties.FindAsync(id);

        if (item is null)
            return NotFound();

        if (await db.Doctors.AnyAsync(d => d.SpecialtyId == id))
            return Conflict(new { message = "Specialty has doctors assigned." });

        db.Specialties.Remove(item);
        await db.SaveChangesAsync();

        return NoContent();
    }
}