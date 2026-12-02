using System.ComponentModel.DataAnnotations;
using DoctorCare.Models.Enums;

namespace DoctorCare.Models;

public class Patient
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string FullName { get; set; } = "";
    [Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
    [MaxLength(20)] public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public UserRole Role { get; set; } = UserRole.Patient;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}