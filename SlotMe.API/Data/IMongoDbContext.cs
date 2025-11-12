using MongoDB.Driver;

namespace SlotMe.API.Data
{
    public interface IMongoDbContext
    {
        IMongoCollection<T> GetCollection<T>(string collectionName);
        IMongoDatabase Database { get; }
    }
}
