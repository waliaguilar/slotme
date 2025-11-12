using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SlotMe.API.Models
{
    public class Appointment
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("patientId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string PatientId { get; set; } = string.Empty;

        [BsonElement("dateTime")]
        public DateTime DateTime { get; set; }

        [BsonElement("duration")]
        public int Duration { get; set; } = 30; // Default 30 minutes

        [BsonElement("status")]
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

        [BsonElement("notes")]
        public string Notes { get; set; } = string.Empty;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum AppointmentStatus
    {
        Scheduled,
        Cancelled,
        Completed
    }
}
