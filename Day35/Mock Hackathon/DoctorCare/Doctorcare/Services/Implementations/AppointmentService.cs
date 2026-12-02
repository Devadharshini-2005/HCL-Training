using DoctorCare.DTOs.Appointment;
using DoctorCare.Exceptions;
using DoctorCare.Models;
using DoctorCare.Models.Enums;
using DoctorCare.Repositories.Interfaces;
using DoctorCare.Services.Interfaces;
namespace DoctorCare.Services.Implementations;

public class AppointmentService(IAppointmentRepository appointments, IAvailabilityRepository slots) : IAppointmentService
{
    private static AppointmentResponse Map(Appointment a) => new(a.Id, a.PatientId, a.Patient?.FullName ?? "",
        a.DoctorId, a.Doctor?.FullName ?? "", a.AvailabilityId, a.AppointmentDate, a.Status, a.Mode,
        a.PaymentStatus, a.Notes, a.CreatedAt);
    public async Task<AppointmentResponse> BookAsync(int patientId, AppointmentCreateRequest r)
    {
        if (!await appointments.PatientExistsAsync(patientId)) throw new NotFoundException("Patient not found.");
        var slot = await slots.GetByIdForDoctorAsync(r.DoctorId, r.AvailabilityId) ?? throw new NotFoundException("Slot not found for this doctor.");
        if (slot.IsBooked || slot.SlotStart <= DateTime.UtcNow) throw new SlotUnavailableException("Slot is no longer available.");
        slot.IsBooked = true;
        var a = new Appointment
        {
            PatientId = patientId,
            DoctorId = r.DoctorId,
            AvailabilityId = slot.Id,
            AppointmentDate = slot.SlotStart,
            Mode = r.Mode,
            Notes = r.Notes?.Trim(),
            Status = AppointmentStatus.Booked
        };
        await appointments.AddAsync(a); await appointments.SaveChangesAsync();
        var saved = await appointments.GetByIdAsync(a.Id) ?? a; return Map(saved);
    }
    public async Task<List<AppointmentResponse>> GetPatientHistoryAsync(int patientId) =>
        (await appointments.GetPatientHistoryAsync(patientId)).Select(Map).ToList();
    public async Task<List<AppointmentResponse>> GetDoctorAppointmentsAsync(int doctorId, DateTime? date = null) =>
        (await appointments.GetDoctorAppointmentsAsync(doctorId, date)).Select(Map).ToList();
    public async Task<AppointmentResponse?> GetByIdAsync(int id) { var a = await appointments.GetByIdAsync(id); return a is null ? null : Map(a); }
    public async Task<AppointmentResponse> CancelAsync(int id)
    {
        var a = await appointments.GetByIdAsync(id) ?? throw new NotFoundException("Appointment not found.");
        if (a.Status != AppointmentStatus.Booked) throw new BookingException("Only booked appointments can be cancelled.");
        a.Status = AppointmentStatus.Cancelled;
        if (a.Availability != null) a.Availability.IsBooked = false;
        await appointments.SaveChangesAsync(); return Map(a);
    }
    public async Task<AppointmentResponse> CompleteAsync(int id)
    {
        var a = await appointments.GetByIdAsync(id) ?? throw new NotFoundException("Appointment not found.");
        if (a.Status != AppointmentStatus.Booked) throw new BookingException("Only booked appointments can be completed.");
        a.Status = AppointmentStatus.Completed; await appointments.SaveChangesAsync(); return Map(a);
    }
}

