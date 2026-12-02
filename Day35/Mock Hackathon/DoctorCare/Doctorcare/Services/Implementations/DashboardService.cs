using DoctorCare.DTOs.Dashboard;
using DoctorCare.Repositories.Interfaces;
using DoctorCare.Services.Interfaces;
namespace DoctorCare.Services.Implementations;

public class DashboardService(IPatientRepository patients, IDoctorRepository doctors, ISpecialtyRepository specialties, IAppointmentRepository appointments) : IDashboardService
{
    public async Task<DashboardSummaryResponse> GetSummaryAsync()
    {
        var today = DateTime.UtcNow.Date;
        return new DashboardSummaryResponse(await patients.CountAsync(), await doctors.CountActiveAsync(),
            await specialties.CountAsync(), await appointments.CountTodayAsync(today),
            await appointments.CountUpcomingAsync(DateTime.UtcNow), await appointments.CountCancelledAsync());
    }
}
