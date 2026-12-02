using System.ComponentModel.DataAnnotations;
using DoctorCare.Models.Enums;

namespace DoctorCare.Models;

public class Appointment
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    public int AvailabilityId { get; set; }
    public Availability? Availability { get; set; }
    public DateTime AppointmentDate { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;
    public ConsultationMode Mode { get; set; } = ConsultationMode.InPerson;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    [MaxLength(1000)] public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}