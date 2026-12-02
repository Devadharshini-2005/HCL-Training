using DoctorCare.Models;
namespace DoctorCare.Repositories.Interfaces;

public interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(int id);
    Task<List<Appointment>> GetPatientHistoryAsync(int patientId);
    Task<List<Appointment>> GetDoctorAppointmentsAsync(int doctorId, DateTime? date = null);
    Task<bool> PatientExistsAsync(int patientId);
    Task<int> CountTodayAsync(DateTime today);
    Task<int> CountUpcomingAsync(DateTime now);
    Task<int> CountCancelledAsync();
    Task AddAsync(Appointment appointment);
    Task SaveChangesAsync();
}
