namespace SlotMe.API.Data
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string PatientsCollectionName { get; set; } = string.Empty;
        public string AppointmentsCollectionName { get; set; } = string.Empty;
    }
}
