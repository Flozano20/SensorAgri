using MongoDB.Driver;

namespace SensorAgricola.Infrastructure.MongoDB
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext()
        {
            var client =
                new MongoClient(
                    "mongodb://localhost:27017");

            _database =
                client.GetDatabase(
                    "sensor_agricola");
        }

        public IMongoDatabase Database
        {
            get { return _database; }
        }
    }
}