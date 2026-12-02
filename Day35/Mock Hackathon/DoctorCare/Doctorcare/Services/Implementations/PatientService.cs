using DoctorCare.DTOs.Patient;
using DoctorCare.Repositories.Interfaces;
using DoctorCare.Services.Interfaces;
namespace DoctorCare.Services.Implementations;

public class PatientService(IPatientRepository patients) : IPatientService
{
    public async Task<PatientResponse?> GetByIdAsync(int id)
    {
        var p = await patients.GetByIdAsync(id);
        return p is null ? null : new PatientResponse(p.Id, p.FullName, p.Email, p.Phone, p.CreatedAt);
    }
}
