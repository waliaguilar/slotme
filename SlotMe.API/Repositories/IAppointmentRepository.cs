using SlotMe.API.Models;

namespace SlotMe.API.Repositories
{
    public interface IAppointmentRepository
    {
        Task<IEnumerable<Appointment>> GetAllAsync();
        Task<Appointment?> GetByIdAsync(string id);
        Task<IEnumerable<Appointment>> GetByPatientIdAsync(string patientId);
        Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<Appointment> CreateAsync(Appointment appointment);
        Task<bool> UpdateAsync(string id, Appointment appointment);
        Task<bool> DeleteAsync(string id);
        Task<bool> IsTimeSlotAvailableAsync(DateTime dateTime, int duration, string? excludeAppointmentId = null);
        Task<IEnumerable<Appointment>> GetConflictingAppointmentsAsync(DateTime dateTime, int duration);
    }
}
