using MongoDB.Driver;
using SensorAgricola.Shared.Models;

namespace SensorAgricola.Infrastructure.MongoDB
{
    public class BalanceRepository
    {
        private readonly IMongoCollection<BalanceParcela> _collection;

        public BalanceRepository()
        {
            var client =
                new MongoClient(
                    "mongodb://localhost:27017");

            var database =
                client.GetDatabase(
                    "sensor_agricola");

            _collection =
                database.GetCollection<BalanceParcela>(
                    "balances");
        }

        public async Task GuardarAsync(
            BalanceParcela balance)
        {
            var filtro =
                Builders<BalanceParcela>.Filter
                    .Eq(
                        x => x.ParcelaId,
                        balance.ParcelaId);

            await _collection.ReplaceOneAsync(
                filtro,
                balance,
                new ReplaceOptions
                {
                    IsUpsert = true
                });
        }

        public async Task<BalanceParcela?> ObtenerAsync(
            string parcelaId)
        {
            var filtro =
                Builders<BalanceParcela>.Filter
                    .Eq(
                        x => x.ParcelaId,
                        parcelaId);

            return await _collection
                .Find(filtro)
                .FirstOrDefaultAsync();
        }

        public async Task<List<BalanceParcela>> ObtenerTodosAsync()
        {
            return await _collection
                .Find(_ => true)
                .ToListAsync();
        }
    }
}