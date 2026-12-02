namespace DoctorCare.DTOs.Auth;

public record AuthResponse(int PatientId, string FullName, string Email, string Token);
