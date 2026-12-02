using DoctorCare.Models.Enums;
using System.ComponentModel.DataAnnotations;
namespace DoctorCare.DTOs.Appointment;

public class AppointmentCreateRequest
{
    [Required] public int DoctorId { get; set; }
    [Required] public int AvailabilityId { get; set; }
    public ConsultationMode Mode { get; set; } = ConsultationMode.InPerson;
    [MaxLength(1000)] public string? Notes { get; set; }
}
