namespace DoctorCare.DTOs.Dashboard;

public record DashboardSummaryResponse(
    int Patients, int Doctors, int Specialties, int TodayAppointments,
    int UpcomingAppointments, int CancelledAppointments);
