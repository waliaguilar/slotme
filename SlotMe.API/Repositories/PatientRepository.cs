using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SlotMe.API.Data;
using SlotMe.API.Models;

namespace SlotMe.API.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly IMongoCollection<Patient> _patients;

        public PatientRepository(IMongoDbContext context, IOptions<MongoDbSettings> settings)
        {
            _patients = context.GetCollection<Patient>(settings.Value.PatientsCollectionName);
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await _patients.Find(_ => true).ToListAsync();
        }

        public async Task<Patient?> GetByIdAsync(string id)
        {
            return await _patients.Find(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Patient?> GetByEmailAsync(string email)
        {
            return await _patients.Find(p => p.Email == email).FirstOrDefaultAsync();
        }

        public async Task<Patient> CreateAsync(Patient patient)
        {
            patient.CreatedAt = DateTime.UtcNow;
            patient.UpdatedAt = DateTime.UtcNow;
            await _patients.InsertOneAsync(patient);
            return patient;
        }

        public async Task<bool> UpdateAsync(string id, Patient patient)
        {
            patient.UpdatedAt = DateTime.UtcNow;
            var result = await _patients.ReplaceOneAsync(p => p.Id == id, patient);
            return result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _patients.DeleteOneAsync(p => p.Id == id);
            return result.DeletedCount > 0;
        }

        public async Task<bool> ExistsAsync(string id)
        {
            var count = await _patients.CountDocumentsAsync(p => p.Id == id);
            return count > 0;
        }
    }
}
