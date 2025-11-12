namespace SlotMe.API.Models.DTOs
{
    public class AppointmentDto
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public int Duration { get; set; }
        public AppointmentStatus Status { get; set; }
        public string Notes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public PatientDto? Patient { get; set; }
    }

    public class CreateAppointmentDto
    {
        public string PatientId { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public int Duration { get; set; } = 30;
        public string Notes { get; set; } = string.Empty;
    }

    public class UpdateAppointmentDto
    {
        public DateTime DateTime { get; set; }
        public int Duration { get; set; }
        public AppointmentStatus Status { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class AvailableSlotDto
    {
        public DateTime DateTime { get; set; }
        public bool IsAvailable { get; set; }
    }
}
