using System.ComponentModel.DataAnnotations;

namespace DoctorCare.Models;

public class Doctor
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string FullName { get; set; } = "";
    [Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = "";
    [MaxLength(20)] public string? Phone { get; set; }
    [Required, MaxLength(150)] public string Qualification { get; set; } = "";
    [Range(0, 70)] public int ExperienceYears { get; set; }
    [Range(0, 100000)] public decimal ConsultationFee { get; set; }
    public bool IsActive { get; set; } = true;
    public int SpecialtyId { get; set; }
    public Specialty? Specialty { get; set; }
    public ICollection<Availability> Availabilities { get; set; } = new List<Availability>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
