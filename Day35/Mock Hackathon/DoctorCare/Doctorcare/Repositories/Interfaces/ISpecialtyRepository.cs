using DoctorCare.Models;
namespace DoctorCare.Repositories.Interfaces;

public interface ISpecialtyRepository
{
    Task<List<Specialty>> GetAllAsync();
    Task<Specialty?> GetByIdAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task<bool> HasDoctorsAsync(int specialtyId);
    Task<int> CountAsync();
    Task AddAsync(Specialty specialty);
    void Remove(Specialty specialty);
    Task SaveChangesAsync();
}
