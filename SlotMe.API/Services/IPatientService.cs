using SlotMe.API.Models.DTOs;

namespace SlotMe.API.Services
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllPatientsAsync();
        Task<PatientDto?> GetPatientByIdAsync(string id);
        Task<PatientDto> CreatePatientAsync(CreatePatientDto createPatientDto);
        Task<PatientDto?> UpdatePatientAsync(string id, UpdatePatientDto updatePatientDto);
        Task<bool> DeletePatientAsync(string id);
        Task<bool> PatientExistsAsync(string id);
    }
}
