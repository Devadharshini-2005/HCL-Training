namespace DoctorCare.DTOs.Availability;

public record AvailabilityResponse(int Id, int DoctorId, DateTime SlotStart, DateTime SlotEnd, bool IsBooked);
