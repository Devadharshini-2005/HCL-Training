using DoctorCare.Data;
using DoctorCare.Models;
using DoctorCare.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace DoctorCare.Repositories.Implementations;

public class SpecialtyRepository(ApplicationDbContext db) : ISpecialtyRepository
{
    public Task<List<Specialty>> GetAllAsync() => db.Specialties.AsNoTracking().Include(s => s.Doctors).OrderBy(s => s.Name).ToListAsync();
    public Task<Specialty?> GetByIdAsync(int id) => db.Specialties.Include(s => s.Doctors).FirstOrDefaultAsync(s => s.Id == id);
    public Task<bool> NameExistsAsync(string name, int? excludeId = null) =>
        db.Specialties.AnyAsync(s => s.Name.ToLower() == name.Trim().ToLower() && (!excludeId.HasValue || s.Id != excludeId.Value));
    public Task<bool> HasDoctorsAsync(int id) => db.Doctors.AnyAsync(d => d.SpecialtyId == id);
    public Task<int> CountAsync() => db.Specialties.CountAsync();
    public async Task AddAsync(Specialty item) => await db.Specialties.AddAsync(item);
    public void Remove(Specialty item) => db.Specialties.Remove(item);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}

