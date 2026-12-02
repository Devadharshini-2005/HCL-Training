namespace DoctorCare.DTOs.Patient;

public record PatientResponse(int Id, string FullName, string Email, string? Phone, DateTime CreatedAt);
