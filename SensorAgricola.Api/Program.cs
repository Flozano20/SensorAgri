using SensorAgricola.Api.Services;
using SensorAgricola.Infrastructure.Kafka;
using SensorAgricola.Infrastructure.MongoDB;

var builder =
    WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

// ========================================
// KAFKA
// ========================================

builder.Services.AddSingleton<
    IKafkaProducer,
    KafkaProducer>();

// ========================================
// SERVICIOS
// ========================================

builder.Services.AddSingleton<
    GeneradorService>();

builder.Services.AddSingleton<
    BalanceRepository>();

// ========================================
// CORS
// ========================================

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "WebApp",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app =
    builder.Build();

// ========================================
// SWAGGER
// ========================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

// ========================================
// MIDDLEWARE
// ========================================

app.UseHttpsRedirection();

app.UseCors("WebApp");

app.MapControllers();

app.Run();