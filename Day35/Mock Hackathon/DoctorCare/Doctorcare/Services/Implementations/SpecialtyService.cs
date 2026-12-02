using DoctorCare.DTOs.Specialty;
using DoctorCare.Exceptions;
using DoctorCare.Models;
using DoctorCare.Repositories.Interfaces;
using DoctorCare.Services.Interfaces;
namespace DoctorCare.Services.Implementations;

public class SpecialtyService(ISpecialtyRepository repo) : ISpecialtyService
{
    private static SpecialtyResponse Map(Specialty s) => new(s.Id, s.Name, s.Description, s.Doctors?.Count ?? 0);
    public async Task<List<SpecialtyResponse>> GetAllAsync() => (await repo.GetAllAsync()).Select(Map).ToList();
    public async Task<SpecialtyResponse?> GetByIdAsync(int id) { var s = await repo.GetByIdAsync(id); return s is null ? null : Map(s); }
    public async Task<SpecialtyResponse> CreateAsync(SpecialtyRequest r)
    {
        var name = r.Name.Trim();
        if (await repo.NameExistsAsync(name)) throw new InvalidOperationException("Specialty name already exists.");
        var s = new Specialty { Name = name, Description = r.Description?.Trim() };
        await repo.AddAsync(s); await repo.SaveChangesAsync(); return Map(s);
    }
    public async Task<SpecialtyResponse> UpdateAsync(int id, SpecialtyRequest r)
    {
        var s = await repo.GetByIdAsync(id) ?? throw new NotFoundException("Specialty not found.");
        var name = r.Name.Trim();
        if (await repo.NameExistsAsync(name, id)) throw new InvalidOperationException("Specialty name already exists.");
        s.Name = name; s.Description = r.Description?.Trim(); await repo.SaveChangesAsync(); return Map(s);
    }
    public async Task DeleteAsync(int id)
    {
        var s = await repo.GetByIdAsync(id) ?? throw new NotFoundException("Specialty not found.");
        if (await repo.HasDoctorsAsync(id)) throw new InvalidOperationException("Specialty has doctors assigned.");
        repo.Remove(s); await repo.SaveChangesAsync();
    }
}
