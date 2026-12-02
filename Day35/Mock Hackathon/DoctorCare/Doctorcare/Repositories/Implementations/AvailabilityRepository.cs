using DoctorCare.Data;
using DoctorCare.Models;
using DoctorCare.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace DoctorCare.Repositories.Implementations;

public class AvailabilityRepository(ApplicationDbContext db) : IAvailabilityRepository
{
    public Task<List<Availability>> GetAvailableSlotsAsync(int doctorId, DateTime? date = null)
    {
        var q = db.Availabilities.AsNoTracking().Where(a => a.DoctorId == doctorId && !a.IsBooked && a.SlotStart > DateTime.UtcNow);
        if (date.HasValue) q = q.Where(a => a.SlotStart.Date == date.Value.Date);
        return q.OrderBy(a => a.SlotStart).ToListAsync();
    }
    public Task<Availability?> GetByIdForDoctorAsync(int doctorId, int slotId) =>
        db.Availabilities.FirstOrDefaultAsync(a => a.Id == slotId && a.DoctorId == doctorId);
    public Task<Availability?> GetByIdAsync(int slotId) => db.Availabilities.FirstOrDefaultAsync(a => a.Id == slotId);
    public Task<bool> DoctorIsActiveAsync(int doctorId) => db.Doctors.AnyAsync(d => d.Id == doctorId && d.IsActive);
    public Task<bool> SlotExistsAsync(int doctorId, DateTime start, DateTime end) =>
        db.Availabilities.AnyAsync(a => a.DoctorId == doctorId && a.SlotStart == start && a.SlotEnd == end);
    public async Task AddAsync(Availability slot) => await db.Availabilities.AddAsync(slot);
    public void Remove(Availability slot) => db.Availabilities.Remove(slot);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
