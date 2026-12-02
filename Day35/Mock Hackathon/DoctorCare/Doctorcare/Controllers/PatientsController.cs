using DoctorCare.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorCare.Controllers;

[ApiController]
[Route("api/patients")]
public class PatientsController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var patient = await db.Patients.AsNoTracking().Where(p => p.Id == id)
            .Select(p => new { p.Id, p.FullName, p.Email, p.Phone, p.CreatedAt }).FirstOrDefaultAsync();
        return patient is null ? NotFound() : Ok(patient);
    }
}
