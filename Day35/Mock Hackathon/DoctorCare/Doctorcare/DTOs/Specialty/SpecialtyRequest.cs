using System.ComponentModel.DataAnnotations;
namespace DoctorCare.DTOs.Specialty;

public class SpecialtyRequest
{
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(500)] public string? Description { get; set; }
}
