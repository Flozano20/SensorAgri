using SensorAgricola.Worker.Kafka;

namespace SensorAgricola.Worker
{
    public class Worker : BackgroundService
    {
        private readonly KafkaConsumerService _consumer;

        public Worker(
            KafkaConsumerService consumer)
        {
            _consumer = consumer;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            await _consumer.EscucharAsync(
                stoppingToken);
        }
    }
}