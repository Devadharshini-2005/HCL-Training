using DoctorCare.Models;
namespace DoctorCare.Repositories.Interfaces;

public interface IAvailabilityRepository
{
    Task<List<Availability>> GetAvailableSlotsAsync(int doctorId, DateTime? date = null);
    Task<Availability?> GetByIdForDoctorAsync(int doctorId, int slotId);
    Task<Availability?> GetByIdAsync(int slotId);
    Task<bool> DoctorIsActiveAsync(int doctorId);
    Task<bool> SlotExistsAsync(int doctorId, DateTime start, DateTime end);
    Task AddAsync(Availability slot);
    void Remove(Availability slot);
    Task SaveChangesAsync();
}
