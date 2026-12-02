using DoctorCare.DTOs.Doctor;
namespace DoctorCare.Services.Interfaces;

public interface IDoctorService
{
    Task<List<DoctorResponse>> GetAllAsync(int? specialtyId = null);
    Task<DoctorResponse?> GetByIdAsync(int id);
    Task<DoctorResponse> CreateAsync(DoctorCreateRequest request);
    Task<DoctorResponse> UpdateAsync(int id, DoctorCreateRequest request);
    Task DeactivateAsync(int id);
}
