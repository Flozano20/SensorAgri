using Confluent.Kafka;
using System.Text.Json;
using SensorAgricola.Shared.Models;

namespace SensorAgricola.Infrastructure.Kafka
{
    public class KafkaProducer : IKafkaProducer
    {
        private readonly IProducer<string, string> _producer;

        private const string Topic =
            "lecturas-sensores";

        public KafkaProducer()
        {
            var config =
                new ProducerConfig
                {
                    BootstrapServers =
                        "localhost:9092",

                    Acks =
                        Acks.All
                };

            _producer =
                new ProducerBuilder<string, string>(
                    config)
                .Build();
        }


        public async Task PublicarAsync(
            LecturaSensor lectura)
        {
            string mensaje =
                JsonSerializer.Serialize(
                    lectura);

            await _producer.ProduceAsync(
                Topic,
                new Message<string, string>
                {
                    Key =
                        lectura.ParcelaId,

                    Value =
                        mensaje
                });
        }


        public async Task PublicarLoteAsync(
            IEnumerable<LecturaSensor> lecturas)
        {
            foreach (var lectura in lecturas)
            {
                await PublicarAsync(
                    lectura);
            }
        }
    }
}