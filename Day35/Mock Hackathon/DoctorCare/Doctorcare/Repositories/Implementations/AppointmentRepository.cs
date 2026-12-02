using DoctorCare.Data;
using DoctorCare.Models;
using DoctorCare.Models.Enums;
using DoctorCare.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace DoctorCare.Repositories.Implementations;

public class AppointmentRepository(ApplicationDbContext db) : IAppointmentRepository
{
    public Task<Appointment?> GetByIdAsync(int id) => db.Appointments
        .Include(a => a.Patient).Include(a => a.Doctor).Include(a => a.Availability)
        .FirstOrDefaultAsync(a => a.Id == id);
    public Task<List<Appointment>> GetPatientHistoryAsync(int patientId) => db.Appointments.AsNoTracking()
        .Include(a => a.Doctor).ThenInclude(d => d!.Specialty).Include(a => a.Availability)
        .Include(a => a.Patient).Where(a => a.PatientId == patientId)
        .OrderByDescending(a => a.AppointmentDate).ToListAsync();
    public Task<List<Appointment>> GetDoctorAppointmentsAsync(int doctorId, DateTime? date = null)
    {
        var q = db.Appointments.AsNoTracking().Include(a => a.Patient).Include(a => a.Availability)
            .Where(a => a.DoctorId == doctorId);
        if (date.HasValue) q = q.Where(a => a.AppointmentDate.Date == date.Value.Date);
        return q.OrderBy(a => a.AppointmentDate).ToListAsync();
    }
    public Task<bool> PatientExistsAsync(int id) => db.Patients.AnyAsync(p => p.Id == id);
    public Task<int> CountTodayAsync(DateTime today) => db.Appointments.CountAsync(a => a.AppointmentDate.Date == today);
    public Task<int> CountUpcomingAsync(DateTime now) => db.Appointments.CountAsync(a => a.AppointmentDate >= now && a.Status == AppointmentStatus.Booked);
    public Task<int> CountCancelledAsync() => db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Cancelled);
    public async Task AddAsync(Appointment appointment) => await db.Appointments.AddAsync(appointment);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
