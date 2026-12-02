using System.ComponentModel.DataAnnotations;

namespace DoctorCare.Models;

public class Availability
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    [Required] public DateTime SlotStart { get; set; }
    [Required] public DateTime SlotEnd { get; set; }
    public bool IsBooked { get; set; }
}