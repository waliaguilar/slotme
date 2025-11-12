using AutoMapper;
using SlotMe.API.Models;
using SlotMe.API.Models.DTOs;
using SlotMe.API.Repositories;

namespace SlotMe.API.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IMapper _mapper;

        public PatientService(IPatientRepository patientRepository, IMapper mapper)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PatientDto>> GetAllPatientsAsync()
        {
            var patients = await _patientRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<PatientDto>>(patients);
        }

        public async Task<PatientDto?> GetPatientByIdAsync(string id)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            return patient != null ? _mapper.Map<PatientDto>(patient) : null;
        }

        public async Task<PatientDto> CreatePatientAsync(CreatePatientDto createPatientDto)
        {
            // Check if email already exists
            var existingPatient = await _patientRepository.GetByEmailAsync(createPatientDto.Email);
            if (existingPatient != null)
            {
                throw new InvalidOperationException("A patient with this email already exists.");
            }

            var patient = _mapper.Map<Patient>(createPatientDto);
            var createdPatient = await _patientRepository.CreateAsync(patient);
            return _mapper.Map<PatientDto>(createdPatient);
        }

        public async Task<PatientDto?> UpdatePatientAsync(string id, UpdatePatientDto updatePatientDto)
        {
            var existingPatient = await _patientRepository.GetByIdAsync(id);
            if (existingPatient == null)
            {
                return null;
            }

            // Check if email is being changed and if it already exists
            if (updatePatientDto.Email != existingPatient.Email)
            {
                var patientWithEmail = await _patientRepository.GetByEmailAsync(updatePatientDto.Email);
                if (patientWithEmail != null)
                {
                    throw new InvalidOperationException("A patient with this email already exists.");
                }
            }

            var updatedPatient = _mapper.Map<Patient>(updatePatientDto);
            updatedPatient.Id = id;
            updatedPatient.CreatedAt = existingPatient.CreatedAt;

            var success = await _patientRepository.UpdateAsync(id, updatedPatient);
            if (!success)
            {
                return null;
            }

            return _mapper.Map<PatientDto>(updatedPatient);
        }

        public async Task<bool> DeletePatientAsync(string id)
        {
            return await _patientRepository.DeleteAsync(id);
        }

        public async Task<bool> PatientExistsAsync(string id)
        {
            return await _patientRepository.ExistsAsync(id);
        }
    }
}
