using DoctorCare.DTOs.Patient;
namespace DoctorCare.Services.Interfaces;

public interface IPatientService { Task<PatientResponse?> GetByIdAsync(int id); }
