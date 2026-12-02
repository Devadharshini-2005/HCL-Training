using System.ComponentModel.DataAnnotations;
namespace DoctorCare.DTOs.Auth;

public class LoginRequest
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
