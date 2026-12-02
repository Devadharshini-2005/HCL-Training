using DoctorCare.Data;
using DoctorCare.DTOs.Appointment;
using DoctorCare.Models;
using DoctorCare.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DoctorCare.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentsController(ApplicationDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Book(AppointmentCreateRequest request, [FromQuery] int patientId)
    {
        if (!await db.Patients.AnyAsync(p => p.Id == patientId)) return NotFound(new { message = "Patient not found." });
        var slot = await db.Availabilities.Include(a => a.Doctor).FirstOrDefaultAsync(a => a.Id == request.AvailabilityId && a.DoctorId == request.DoctorId);
        if (slot is null) return NotFound(new { message = "Availability slot not found." });
        if (slot.IsBooked || slot.SlotStart <= DateTime.UtcNow) return Conflict(new { message = "Slot is no longer available." });
        slot.IsBooked = true;
        var appointment = new Appointment
        {
            PatientId = patientId,
            DoctorId = request.DoctorId,
            AvailabilityId = slot.Id,
            AppointmentDate = slot.SlotStart,
            Mode = request.Mode,
            Notes = request.Notes
        };
        db.Appointments.Add(appointment);
        await db.SaveChangesAsync();
        return Ok(await db.Appointments.Include(a => a.Doctor).Include(a => a.Patient).FirstAsync(a => a.Id == appointment.Id));
    }

    [HttpGet("patient/{patientId:int}")]
    public async Task<IActionResult> PatientHistory(int patientId)
       => Ok(await db.Appointments.Include(a => a.Doctor).ThenInclude(d => d!.Specialty).Include(a => a.Availability)
        .Where(a => a.PatientId == patientId).OrderByDescending(a => a.AppointmentDate).ToListAsync());

    [HttpGet("doctor/{doctorId:int}")]
    public async Task<IActionResult> DoctorAppointments(int doctorId, [FromQuery] DateTime? date)
    {
        var query = db.Appointments.Include(a => a.Patient).Include(a => a.Availability).Where(a => a.DoctorId == doctorId);
        if (date.HasValue) query = query.Where(a => a.AppointmentDate.Date == date.Value.Date);
        return Ok(await query.OrderBy(a => a.AppointmentDate).ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var appointment = await db.Appointments.Include(a => a.Patient).Include(a => a.Doctor).Include(a => a.Availability).FirstOrDefaultAsync(a => a.Id == id);
        return appointment is null ? NotFound() : Ok(appointment);
    }

    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var appointment = await db.Appointments.Include(a => a.Availability).FirstOrDefaultAsync(a => a.Id == id);
        if (appointment is null) return NotFound();
        if (appointment.Status != AppointmentStatus.Booked) return Conflict(new { message = "Only booked appointments can be cancelled." });
        appointment.Status = AppointmentStatus.Cancelled;
        if (appointment.Availability != null) appointment.Availability.IsBooked = false;
        await db.SaveChangesAsync();
        return Ok(appointment);
    }

    [HttpPatch("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        var appointment = await db.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();
        if (appointment.Status != AppointmentStatus.Booked) return Conflict(new { message = "Appointment is not in booked status." });
        appointment.Status = AppointmentStatus.Completed;
        await db.SaveChangesAsync();
        return Ok(appointment);
    }
}
