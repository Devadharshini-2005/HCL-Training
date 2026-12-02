using System.ComponentModel.DataAnnotations;
namespace DoctorCare.DTOs.Auth;

public class RegisterRequest
{
    [Required, MaxLength(100)] public string FullName { get; set; } = "";
    [Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = "";
    [Required, MinLength(8)] public string Password { get; set; } = "";
    [MaxLength(20)] public string? Phone { get; set; }
}

