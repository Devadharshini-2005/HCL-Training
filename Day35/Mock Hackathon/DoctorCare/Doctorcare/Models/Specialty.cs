using System.ComponentModel.DataAnnotations;

namespace DoctorCare.Models;

public class Specialty
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(500)] public string? Description { get; set; }
    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}