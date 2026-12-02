using System.ComponentModel.DataAnnotations;
namespace DoctorCare.DTOs.Doctor;

public class DoctorCreateRequest
{
    [Required, MaxLength(100)] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public string? Phone { get; set; }
    [Required] public string Qualification { get; set; } = "";
    [Range(0, 70)] public int ExperienceYears { get; set; }
    [Range(0, 100000)] public decimal ConsultationFee { get; set; }
    [Required] public int SpecialtyId { get; set; }
}
