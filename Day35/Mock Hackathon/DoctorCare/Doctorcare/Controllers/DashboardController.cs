using DoctorCare.Data;
using DoctorCare.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorCare.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> Summary()
    {
        var today = DateTime.UtcNow.Date;
        return Ok(new
        {
            Patients = await db.Patients.CountAsync(),
            Doctors = await db.Doctors.CountAsync(d => d.IsActive),
            Specialties = await db.Specialties.CountAsync(),
            TodayAppointments = await db.Appointments.CountAsync(a => a.AppointmentDate.Date == today),
            UpcomingAppointments = await db.Appointments.CountAsync(a => a.AppointmentDate >= DateTime.UtcNow && a.Status == AppointmentStatus.Booked),
            CancelledAppointments = await db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Cancelled)
        });
    }
}
