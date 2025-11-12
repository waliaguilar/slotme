using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SlotMe.API.Data;
using SlotMe.API.Models;

namespace SlotMe.API.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly IMongoCollection<Appointment> _appointments;

        public AppointmentRepository(IMongoDbContext context, IOptions<MongoDbSettings> settings)
        {
            _appointments = context.GetCollection<Appointment>(settings.Value.AppointmentsCollectionName);
        }

        public async Task<IEnumerable<Appointment>> GetAllAsync()
        {
            return await _appointments.Find(_ => true).ToListAsync();
        }

        public async Task<Appointment?> GetByIdAsync(string id)
        {
            return await _appointments.Find(a => a.Id == id).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Appointment>> GetByPatientIdAsync(string patientId)
        {
            return await _appointments.Find(a => a.PatientId == patientId).ToListAsync();
        }

        public async Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _appointments.Find(a => a.DateTime >= startDate && a.DateTime <= endDate).ToListAsync();
        }

        public async Task<Appointment> CreateAsync(Appointment appointment)
        {
            appointment.CreatedAt = DateTime.UtcNow;
            appointment.UpdatedAt = DateTime.UtcNow;
            await _appointments.InsertOneAsync(appointment);
            return appointment;
        }

        public async Task<bool> UpdateAsync(string id, Appointment appointment)
        {
            appointment.UpdatedAt = DateTime.UtcNow;
            var result = await _appointments.ReplaceOneAsync(a => a.Id == id, appointment);
            return result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _appointments.DeleteOneAsync(a => a.Id == id);
            return result.DeletedCount > 0;
        }

        public async Task<bool> IsTimeSlotAvailableAsync(DateTime dateTime, int duration, string? excludeAppointmentId = null)
        {
            var endTime = dateTime.AddMinutes(duration);
            
            var filter = Builders<Appointment>.Filter.And(
                Builders<Appointment>.Filter.Ne(a => a.Status, AppointmentStatus.Cancelled),
                Builders<Appointment>.Filter.Or(
                    // Appointment starts during the requested slot
                    Builders<Appointment>.Filter.And(
                        Builders<Appointment>.Filter.Gte(a => a.DateTime, dateTime),
                        Builders<Appointment>.Filter.Lt(a => a.DateTime, endTime)
                    ),
                    // Appointment ends during the requested slot
                    Builders<Appointment>.Filter.And(
                        Builders<Appointment>.Filter.Lt(a => a.DateTime, dateTime),
                        Builders<Appointment>.Filter.Gt(a => a.DateTime.AddMinutes(a.Duration), dateTime)
                    ),
                    // Appointment completely encompasses the requested slot
                    Builders<Appointment>.Filter.And(
                        Builders<Appointment>.Filter.Lte(a => a.DateTime, dateTime),
                        Builders<Appointment>.Filter.Gte(a => a.DateTime.AddMinutes(a.Duration), endTime)
                    )
                )
            );

            if (!string.IsNullOrEmpty(excludeAppointmentId))
            {
                filter = Builders<Appointment>.Filter.And(
                    filter,
                    Builders<Appointment>.Filter.Ne(a => a.Id, excludeAppointmentId)
                );
            }

            var conflictingAppointments = await _appointments.CountDocumentsAsync(filter);
            return conflictingAppointments == 0;
        }

        public async Task<IEnumerable<Appointment>> GetConflictingAppointmentsAsync(DateTime dateTime, int duration)
        {
            var endTime = dateTime.AddMinutes(duration);
            
            var filter = Builders<Appointment>.Filter.And(
                Builders<Appointment>.Filter.Ne(a => a.Status, AppointmentStatus.Cancelled),
                Builders<Appointment>.Filter.Or(
                    // Appointment starts during the requested slot
                    Builders<Appointment>.Filter.And(
                        Builders<Appointment>.Filter.Gte(a => a.DateTime, dateTime),
                        Builders<Appointment>.Filter.Lt(a => a.DateTime, endTime)
                    ),
                    // Appointment ends during the requested slot
                    Builders<Appointment>.Filter.And(
                        Builders<Appointment>.Filter.Lt(a => a.DateTime, dateTime),
                        Builders<Appointment>.Filter.Gt(a => a.DateTime.AddMinutes(a.Duration), dateTime)
                    ),
                    // Appointment completely encompasses the requested slot
                    Builders<Appointment>.Filter.And(
                        Builders<Appointment>.Filter.Lte(a => a.DateTime, dateTime),
                        Builders<Appointment>.Filter.Gte(a => a.DateTime.AddMinutes(a.Duration), endTime)
                    )
                )
            );

            return await _appointments.Find(filter).ToListAsync();
        }
    }
}
