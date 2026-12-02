using DoctorCare.Data;
using DoctorCare.Models;
using DoctorCare.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace DoctorCare.Repositories.Implementations;

public class DoctorRepository(ApplicationDbContext db) : IDoctorRepository
{
    public Task<List<Doctor>> GetAllAsync(int? specialtyId = null, bool activeOnly = true)
    {
        var q = db.Doctors.AsNoTracking().Include(d => d.Specialty).AsQueryable();
        if (activeOnly) q = q.Where(d => d.IsActive);
        if (specialtyId.HasValue) q = q.Where(d => d.SpecialtyId == specialtyId.Value);
        return q.OrderBy(d => d.FullName).ToListAsync();
    }
    public Task<Doctor?> GetByIdAsync(int id) => db.Doctors.Include(d => d.Specialty).FirstOrDefaultAsync(d => d.Id == id);
    public Task<Doctor?> GetByEmailAsync(string email) => db.Doctors.FirstOrDefaultAsync(d => d.Email == email.Trim().ToLowerInvariant());
    public Task<bool> EmailExistsAsync(string email, int? excludeId = null) =>
        db.Doctors.AnyAsync(d => d.Email.ToLower() == email.Trim().ToLower() && (!excludeId.HasValue || d.Id != excludeId.Value));
    public Task<bool> SpecialtyExistsAsync(int id) => db.Specialties.AnyAsync(s => s.Id == id);
    public Task<int> CountActiveAsync() => db.Doctors.CountAsync(d => d.IsActive);
    public async Task AddAsync(Doctor doctor) => await db.Doctors.AddAsync(doctor);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
