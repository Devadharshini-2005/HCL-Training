using DoctorCare.DTOs.Appointment;
namespace DoctorCare.Services.Interfaces;

public interface IAppointmentService
{
    Task<AppointmentResponse> BookAsync(int patientId, AppointmentCreateRequest request);
    Task<List<AppointmentResponse>> GetPatientHistoryAsync(int patientId);
    Task<List<AppointmentResponse>> GetDoctorAppointmentsAsync(int doctorId, DateTime? date = null);
    Task<AppointmentResponse?> GetByIdAsync(int id);
    Task<AppointmentResponse> CancelAsync(int id);
    Task<AppointmentResponse> CompleteAsync(int id);
}
