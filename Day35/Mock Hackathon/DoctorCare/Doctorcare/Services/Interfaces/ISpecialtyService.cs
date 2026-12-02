using DoctorCare.DTOs.Specialty;
namespace DoctorCare.Services.Interfaces;

public interface ISpecialtyService
{
    Task<List<SpecialtyResponse>> GetAllAsync();
    Task<SpecialtyResponse?> GetByIdAsync(int id);
    Task<SpecialtyResponse> CreateAsync(SpecialtyRequest request);
    Task<SpecialtyResponse> UpdateAsync(int id, SpecialtyRequest request);
    Task DeleteAsync(int id);
}
