using DoctorCare.DTOs.Doctor;
using DoctorCare.Exceptions;
using DoctorCare.Models;
using DoctorCare.Repositories.Interfaces;
using DoctorCare.Services.Interfaces;
namespace DoctorCare.Services.Implementations;

public class DoctorService(IDoctorRepository repo) : IDoctorService
{
    private static DoctorResponse Map(Doctor d) => new(d.Id, d.FullName, d.Email, d.Phone, d.Qualification,
        d.ExperienceYears, d.ConsultationFee, d.IsActive, d.SpecialtyId, d.Specialty?.Name ?? "");
    public async Task<List<DoctorResponse>> GetAllAsync(int? specialtyId = null) => (await repo.GetAllAsync(specialtyId)).Select(Map).ToList();
    public async Task<DoctorResponse?> GetByIdAsync(int id) { var d = await repo.GetByIdAsync(id); return d is null ? null : Map(d); }
    public async Task<DoctorResponse> CreateAsync(DoctorCreateRequest r)
    {
        if (!await repo.SpecialtyExistsAsync(r.SpecialtyId)) throw new ArgumentException("Specialty does not exist.");
        if (await repo.EmailExistsAsync(r.Email)) throw new InvalidOperationException("Doctor email already exists.");
        var d = new Doctor
        {
            FullName = r.FullName.Trim(),
            Email = r.Email.Trim().ToLowerInvariant(),
            Phone = r.Phone,
            Qualification = r.Qualification.Trim(),
            ExperienceYears = r.ExperienceYears,
            ConsultationFee = r.ConsultationFee,
            SpecialtyId = r.SpecialtyId,
            IsActive = true
        };
        await repo.AddAsync(d); await repo.SaveChangesAsync();
        d = await repo.GetByIdAsync(d.Id) ?? d; return Map(d);
    }
    public async Task<DoctorResponse> UpdateAsync(int id, DoctorCreateRequest r)
    {
        var d = await repo.GetByIdAsync(id) ?? throw new NotFoundException("Doctor not found.");
        if (!await repo.SpecialtyExistsAsync(r.SpecialtyId)) throw new ArgumentException("Specialty does not exist.");
        if (await repo.EmailExistsAsync(r.Email, id)) throw new InvalidOperationException("Doctor email already exists.");
        d.FullName = r.FullName.Trim(); d.Email = r.Email.Trim().ToLowerInvariant(); d.Phone = r.Phone;
        d.Qualification = r.Qualification.Trim(); d.ExperienceYears = r.ExperienceYears;
        d.ConsultationFee = r.ConsultationFee; d.SpecialtyId = r.SpecialtyId;
        await repo.SaveChangesAsync(); d = await repo.GetByIdAsync(id) ?? d; return Map(d);
    }
    public async Task DeactivateAsync(int id)
    {
        var d = await repo.GetByIdAsync(id) ?? throw new NotFoundException("Doctor not found.");
        d.IsActive = false; await repo.SaveChangesAsync();
    }
}
