using SensorAgricola.Worker;
using SensorAgricola.Worker.Kafka;
using SensorAgricola.Worker.Processing;
using SensorAgricola.Infrastructure.MongoDB;

var builder =
    Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<
    BalanceRepository>();

builder.Services.AddSingleton<
    SensorProcessor>();

builder.Services.AddSingleton<
    KafkaConsumerService>();

builder.Services.AddHostedService<
    Worker>();

var host =
    builder.Build();

host.Run();