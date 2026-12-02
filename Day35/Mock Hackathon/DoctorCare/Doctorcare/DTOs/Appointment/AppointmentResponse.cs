using DoctorCare.Models.Enums;
namespace DoctorCare.DTOs.Appointment;

public record AppointmentResponse(
    int Id, int PatientId, string PatientName, int DoctorId, string DoctorName,
    int AvailabilityId, DateTime AppointmentDate, AppointmentStatus Status,
    ConsultationMode Mode, PaymentStatus PaymentStatus, string? Notes, DateTime CreatedAt);
