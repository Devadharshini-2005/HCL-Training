using DoctorCare.DTOs.Availability;
using DoctorCare.Exceptions;
using DoctorCare.Models;
using DoctorCare.Repositories.Interfaces;
using DoctorCare.Services.Interfaces;
namespace DoctorCare.Services.Implementations;

public class AvailabilityService(IAvailabilityRepository repo) : IAvailabilityService
{
    private static AvailabilityResponse Map(Availability a) => new(a.Id, a.DoctorId, a.SlotStart, a.SlotEnd, a.IsBooked);
    public async Task<List<AvailabilityResponse>> GetAvailableAsync(int doctorId, DateTime? date = null)
    {
        if (!await repo.DoctorIsActiveAsync(doctorId)) throw new NotFoundException("Active doctor not found.");
        return (await repo.GetAvailableSlotsAsync(doctorId, date)).Select(Map).ToList();
    }
    public async Task<AvailabilityResponse> CreateAsync(int doctorId, AvailabilityCreateRequest r)
    {
        if (!await repo.DoctorIsActiveAsync(doctorId)) throw new NotFoundException("Active doctor not found.");
        if (r.SlotStart <= DateTime.UtcNow || r.SlotEnd <= r.SlotStart) throw new ArgumentException("Slot times must be in the future and end after start.");
        if (await repo.SlotExistsAsync(doctorId, r.SlotStart, r.SlotEnd)) throw new InvalidOperationException("This slot already exists.");
        var slot = new Availability { DoctorId = doctorId, SlotStart = r.SlotStart, SlotEnd = r.SlotEnd, IsBooked = false };
        await repo.AddAsync(slot); await repo.SaveChangesAsync(); return Map(slot);
    }
    public async Task DeleteAsync(int doctorId, int slotId)
    {
        var slot = await repo.GetByIdForDoctorAsync(doctorId, slotId) ?? throw new NotFoundException("Availability slot not found.");
        if (slot.IsBooked) throw new InvalidOperationException("Booked slots cannot be deleted.");
        // Guard against deleting a slot that has a historical appointment: EF relationship is restrictive.
        repo.Remove(slot); await repo.SaveChangesAsync();
    }
}
