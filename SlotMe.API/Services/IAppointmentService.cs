using SlotMe.API.Models.DTOs;

namespace SlotMe.API.Services
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync();
        Task<AppointmentDto?> GetAppointmentByIdAsync(string id);
        Task<IEnumerable<AppointmentDto>> GetAppointmentsByPatientIdAsync(string patientId);
        Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto createAppointmentDto);
        Task<AppointmentDto?> UpdateAppointmentAsync(string id, UpdateAppointmentDto updateAppointmentDto);
        Task<bool> DeleteAppointmentAsync(string id);
        Task<bool> CancelAppointmentAsync(string id);
        Task<IEnumerable<AvailableSlotDto>> GetAvailableSlotsAsync(DateTime date);
        Task<bool> IsTimeSlotAvailableAsync(DateTime dateTime, int duration, string? excludeAppointmentId = null);
    }
}
