using AutoMapper;
using SlotMe.API.Models;
using SlotMe.API.Models.DTOs;
using SlotMe.API.Repositories;

namespace SlotMe.API.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IPatientRepository _patientRepository;
        private readonly IMapper _mapper;

        // Clinic hours: 9:00 AM - 5:00 PM, Monday-Friday
        private readonly TimeSpan _clinicOpenTime = new(9, 0, 0);
        private readonly TimeSpan _clinicCloseTime = new(17, 0, 0);
        private readonly int _defaultSlotDuration = 30; // minutes

        public AppointmentService(
            IAppointmentRepository appointmentRepository,
            IPatientRepository patientRepository,
            IMapper mapper)
        {
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync()
        {
            var appointments = await _appointmentRepository.GetAllAsync();
            var appointmentDtos = new List<AppointmentDto>();

            foreach (var appointment in appointments)
            {
                var appointmentDto = _mapper.Map<AppointmentDto>(appointment);
                
                // Load patient information
                var patient = await _patientRepository.GetByIdAsync(appointment.PatientId);
                if (patient != null)
                {
                    appointmentDto.Patient = _mapper.Map<PatientDto>(patient);
                }

                appointmentDtos.Add(appointmentDto);
            }

            return appointmentDtos;
        }

        public async Task<AppointmentDto?> GetAppointmentByIdAsync(string id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            if (appointment == null)
            {
                return null;
            }

            var appointmentDto = _mapper.Map<AppointmentDto>(appointment);
            
            // Load patient information
            var patient = await _patientRepository.GetByIdAsync(appointment.PatientId);
            if (patient != null)
            {
                appointmentDto.Patient = _mapper.Map<PatientDto>(patient);
            }

            return appointmentDto;
        }

        public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByPatientIdAsync(string patientId)
        {
            var appointments = await _appointmentRepository.GetByPatientIdAsync(patientId);
            var appointmentDtos = new List<AppointmentDto>();

            var patient = await _patientRepository.GetByIdAsync(patientId);
            var patientDto = patient != null ? _mapper.Map<PatientDto>(patient) : null;

            foreach (var appointment in appointments)
            {
                var appointmentDto = _mapper.Map<AppointmentDto>(appointment);
                appointmentDto.Patient = patientDto;
                appointmentDtos.Add(appointmentDto);
            }

            return appointmentDtos;
        }

        public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto createAppointmentDto)
        {
            // Validate patient exists
            var patientExists = await _patientRepository.ExistsAsync(createAppointmentDto.PatientId);
            if (!patientExists)
            {
                throw new InvalidOperationException("Patient not found.");
            }

            // Validate appointment time
            ValidateAppointmentTime(createAppointmentDto.DateTime, createAppointmentDto.Duration);

            // Check if time slot is available
            var isAvailable = await _appointmentRepository.IsTimeSlotAvailableAsync(
                createAppointmentDto.DateTime, 
                createAppointmentDto.Duration);

            if (!isAvailable)
            {
                throw new InvalidOperationException("The requested time slot is not available.");
            }

            var appointment = _mapper.Map<Appointment>(createAppointmentDto);
            var createdAppointment = await _appointmentRepository.CreateAsync(appointment);
            
            var appointmentDto = _mapper.Map<AppointmentDto>(createdAppointment);
            
            // Load patient information
            var patient = await _patientRepository.GetByIdAsync(createdAppointment.PatientId);
            if (patient != null)
            {
                appointmentDto.Patient = _mapper.Map<PatientDto>(patient);
            }

            return appointmentDto;
        }

        public async Task<AppointmentDto?> UpdateAppointmentAsync(string id, UpdateAppointmentDto updateAppointmentDto)
        {
            var existingAppointment = await _appointmentRepository.GetByIdAsync(id);
            if (existingAppointment == null)
            {
                return null;
            }

            // Validate appointment time if it's being changed
            if (updateAppointmentDto.DateTime != existingAppointment.DateTime || 
                updateAppointmentDto.Duration != existingAppointment.Duration)
            {
                ValidateAppointmentTime(updateAppointmentDto.DateTime, updateAppointmentDto.Duration);

                // Check if new time slot is available (excluding current appointment)
                var isAvailable = await _appointmentRepository.IsTimeSlotAvailableAsync(
                    updateAppointmentDto.DateTime, 
                    updateAppointmentDto.Duration, 
                    id);

                if (!isAvailable)
                {
                    throw new InvalidOperationException("The requested time slot is not available.");
                }
            }

            var updatedAppointment = _mapper.Map<Appointment>(updateAppointmentDto);
            updatedAppointment.Id = id;
            updatedAppointment.PatientId = existingAppointment.PatientId;
            updatedAppointment.CreatedAt = existingAppointment.CreatedAt;

            var success = await _appointmentRepository.UpdateAsync(id, updatedAppointment);
            if (!success)
            {
                return null;
            }

            var appointmentDto = _mapper.Map<AppointmentDto>(updatedAppointment);
            
            // Load patient information
            var patient = await _patientRepository.GetByIdAsync(updatedAppointment.PatientId);
            if (patient != null)
            {
                appointmentDto.Patient = _mapper.Map<PatientDto>(patient);
            }

            return appointmentDto;
        }

        public async Task<bool> DeleteAppointmentAsync(string id)
        {
            return await _appointmentRepository.DeleteAsync(id);
        }

        public async Task<bool> CancelAppointmentAsync(string id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            if (appointment == null)
            {
                return false;
            }

            appointment.Status = AppointmentStatus.Cancelled;
            return await _appointmentRepository.UpdateAsync(id, appointment);
        }

        public async Task<IEnumerable<AvailableSlotDto>> GetAvailableSlotsAsync(DateTime date)
        {
            var availableSlots = new List<AvailableSlotDto>();

            // Only show slots for weekdays
            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            {
                return availableSlots;
            }

            // Generate time slots for the day
            var currentSlot = date.Date.Add(_clinicOpenTime);
            var endOfDay = date.Date.Add(_clinicCloseTime);

            while (currentSlot.Add(TimeSpan.FromMinutes(_defaultSlotDuration)) <= endOfDay)
            {
                var isAvailable = await _appointmentRepository.IsTimeSlotAvailableAsync(currentSlot, _defaultSlotDuration);
                
                availableSlots.Add(new AvailableSlotDto
                {
                    DateTime = currentSlot,
                    IsAvailable = isAvailable
                });

                currentSlot = currentSlot.AddMinutes(_defaultSlotDuration);
            }

            return availableSlots;
        }

        public async Task<bool> IsTimeSlotAvailableAsync(DateTime dateTime, int duration, string? excludeAppointmentId = null)
        {
            try
            {
                ValidateAppointmentTime(dateTime, duration);
                return await _appointmentRepository.IsTimeSlotAvailableAsync(dateTime, duration, excludeAppointmentId);
            }
            catch
            {
                return false;
            }
        }

        private void ValidateAppointmentTime(DateTime dateTime, int duration)
        {
            // Check if appointment is in the past
            if (dateTime <= DateTime.UtcNow.AddHours(1)) // Minimum 1 hour advance booking
            {
                throw new InvalidOperationException("Appointments must be booked at least 1 hour in advance.");
            }

            // Check if appointment is too far in the future
            if (dateTime > DateTime.UtcNow.AddDays(30))
            {
                throw new InvalidOperationException("Appointments cannot be booked more than 30 days in advance.");
            }

            // Check if appointment is on a weekend
            if (dateTime.DayOfWeek == DayOfWeek.Saturday || dateTime.DayOfWeek == DayOfWeek.Sunday)
            {
                throw new InvalidOperationException("Appointments cannot be scheduled on weekends.");
            }

            // Check if appointment is within clinic hours
            var appointmentTime = dateTime.TimeOfDay;
            var appointmentEndTime = appointmentTime.Add(TimeSpan.FromMinutes(duration));

            if (appointmentTime < _clinicOpenTime || appointmentEndTime > _clinicCloseTime)
            {
                throw new InvalidOperationException($"Appointments must be scheduled between {_clinicOpenTime:hh\\:mm} and {_clinicCloseTime:hh\\:mm}.");
            }

            // Validate duration
            if (duration <= 0 || duration > 120) // Max 2 hours
            {
                throw new InvalidOperationException("Appointment duration must be between 1 and 120 minutes.");
            }
        }
    }
}
