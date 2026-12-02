namespace DoctorCare.DTOs.Specialty;

public record SpecialtyResponse(int Id, string Name, string? Description, int DoctorCount);
