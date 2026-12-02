using DoctorCare.DTOs.Dashboard;
namespace DoctorCare.Services.Interfaces;

public interface IDashboardService { Task<DashboardSummaryResponse> GetSummaryAsync(); }
