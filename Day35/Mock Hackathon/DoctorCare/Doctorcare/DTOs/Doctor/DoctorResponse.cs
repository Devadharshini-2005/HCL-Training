namespace DoctorCare.DTOs.Doctor;

public record DoctorResponse(
    int Id, string FullName, string Email, string? Phone, string Qualification,
    int ExperienceYears, decimal ConsultationFee, bool IsActive,
    int SpecialtyId, string SpecialtyName);

