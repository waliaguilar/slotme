using SlotMe.API.Models;

namespace SlotMe.API.Repositories
{
    public interface IPatientRepository
    {
        Task<IEnumerable<Patient>> GetAllAsync();
        Task<Patient?> GetByIdAsync(string id);
        Task<Patient?> GetByEmailAsync(string email);
        Task<Patient> CreateAsync(Patient patient);
        Task<bool> UpdateAsync(string id, Patient patient);
        Task<bool> DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
    }
}
