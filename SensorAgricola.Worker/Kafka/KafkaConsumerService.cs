using System.Text.Json;
using Confluent.Kafka;
using SensorAgricola.Shared.Models;
using SensorAgricola.Worker.Processing;

namespace SensorAgricola.Worker.Kafka
{
    public class KafkaConsumerService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly SensorProcessor _processor;

        private const string Topic =
            "lecturas-sensores";

        public KafkaConsumerService(
            SensorProcessor processor)
        {
            _processor = processor;

            var config = new ConsumerConfig
            {
                BootstrapServers =
                    "localhost:9092",

                GroupId =
                    "sensor-agricola-group",

                AutoOffsetReset =
                    AutoOffsetReset.Earliest,

                EnableAutoCommit =
                    true
            };

            _consumer =
                new ConsumerBuilder<string, string>(
                    config)
                .Build();

            _consumer.Subscribe(Topic);
        }

        public async Task EscucharAsync(
            CancellationToken cancellationToken)
        {
            Console.WriteLine(
                "====================================");

            Console.WriteLine(
                "CONSUMIDOR KAFKA INICIADO");

            Console.WriteLine(
                $"Topic: {Topic}");

            Console.WriteLine(
                "Grupo: sensor-agricola-group");

            Console.WriteLine(
                "====================================");

            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        var resultado =
                            _consumer.Consume(
                                cancellationToken);

                        if (resultado == null)
                            continue;

                        Console.WriteLine(
                            $"Partición: {resultado.Partition}");

                        Console.WriteLine(
                            $"Offset: {resultado.Offset}");

                        Console.WriteLine(
                            "Mensaje recibido:");

                        Console.WriteLine(
                            resultado.Message.Value);

                        Console.WriteLine(
                            "------------------------------------");

                        await ProcesarLecturaAsync(
                            resultado.Message.Value);
                    }
                    catch (ConsumeException ex)
                    {
                        Console.WriteLine(
                            $"Error Kafka: {ex.Error.Reason}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine(
                    "Consumidor detenido.");
            }
            finally
            {
                _consumer.Close();
            }
        }

        private async Task ProcesarLecturaAsync(
            string mensaje)
        {
            try
            {
                var lectura =
                    JsonSerializer.Deserialize<LecturaSensor>(
                        mensaje);

                if (lectura == null)
                {
                    Console.WriteLine(
                        "Lectura inválida.");

                    return;
                }

                Console.WriteLine(
                    $"Parcela: {lectura.ParcelaId}");

                Console.WriteLine(
                    $"Sensor: {lectura.SensorId}");

                Console.WriteLine(
                    $"Tipo: {lectura.TipoMedicion}");

                Console.WriteLine(
                    $"Valor: {lectura.Valor}");

                Console.WriteLine(
                    $"Cultivo: {lectura.Cultivo}");

                Console.WriteLine(
                    $"Anomalía: {lectura.EsAnomalia}");

                // Procesar y guardar en MongoDB
                await _processor.ProcesarAsync(
                    lectura);

                Console.WriteLine(
                    "Lectura procesada y guardada en MongoDB.");

                Console.WriteLine(
                    "====================================");
            }
            catch (JsonException ex)
            {
                Console.WriteLine(
                    $"JSON inválido: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Error procesando lectura: {ex.Message}");
            }
        }
    }
}