using DoctorCare.Models;
namespace DoctorCare.Repositories.Interfaces;

public interface IPatientRepository
{
    Task<Patient?> GetByIdAsync(int id);
    Task<Patient?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<int> CountAsync();
    Task AddAsync(Patient patient);
    Task SaveChangesAsync();
}
