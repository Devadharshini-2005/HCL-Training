using DoctorCare.Data;
using DoctorCare.Models;
using DoctorCare.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace DoctorCare.Repositories.Implementations;

public class PatientRepository(ApplicationDbContext db) : IPatientRepository
{
    public Task<Patient?> GetByIdAsync(int id) => db.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    public Task<Patient?> GetByEmailAsync(string email) => db.Patients.FirstOrDefaultAsync(p => p.Email == email.Trim().ToLowerInvariant());
    public Task<bool> EmailExistsAsync(string email) => db.Patients.AnyAsync(p => p.Email == email.Trim().ToLowerInvariant());
    public Task<int> CountAsync() => db.Patients.CountAsync();
    public async Task AddAsync(Patient patient) => await db.Patients.AddAsync(patient);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
