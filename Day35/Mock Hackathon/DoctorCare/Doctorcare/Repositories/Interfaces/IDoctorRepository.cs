using DoctorCare.Models;
namespace DoctorCare.Repositories.Interfaces;

public interface IDoctorRepository
{
    Task<List<Doctor>> GetAllAsync(int? specialtyId = null, bool activeOnly = true);
    Task<Doctor?> GetByIdAsync(int id);
    Task<Doctor?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    Task<bool> SpecialtyExistsAsync(int specialtyId);
    Task<int> CountActiveAsync();
    Task AddAsync(Doctor doctor);
    Task SaveChangesAsync();
}

