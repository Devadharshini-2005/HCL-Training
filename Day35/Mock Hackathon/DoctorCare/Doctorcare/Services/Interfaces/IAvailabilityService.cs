using DoctorCare.DTOs.Availability;
namespace DoctorCare.Services.Interfaces;

public interface IAvailabilityService
{
    Task<List<AvailabilityResponse>> GetAvailableAsync(int doctorId, DateTime? date = null);
    Task<AvailabilityResponse> CreateAsync(int doctorId, AvailabilityCreateRequest request);
    Task DeleteAsync(int doctorId, int slotId);
}
