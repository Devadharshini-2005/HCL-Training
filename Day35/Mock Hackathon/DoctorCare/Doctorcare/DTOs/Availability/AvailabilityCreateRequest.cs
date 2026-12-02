using System.ComponentModel.DataAnnotations;
namespace DoctorCare.DTOs.Availability;

public class AvailabilityCreateRequest
{
    [Required] public DateTime SlotStart { get; set; }
    [Required] public DateTime SlotEnd { get; set; }
}
