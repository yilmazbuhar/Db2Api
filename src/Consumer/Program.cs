using Db2Api.Consumer;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Serilog;
using Tb.Queue.RabbitMQ;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", false, true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", false, true)
    //.AddJsonFile("serilog.json", false, true)
    .AddJsonFile($"serilog.{builder.Environment.EnvironmentName}.json", false, true)
    .AddEnvironmentVariables();

// builder.Services.AddHealthChecks()
//     .AddRabbitMQ("amqp://guest:guest@localhost", name: "rabbitmq-check", failureStatus: HealthStatus.Unhealthy);

// // Add services to the container.
// builder.Services.AddControllers();
// // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

builder.Host.UseSerilog((context, config) =>
{
    config.ReadFrom.Configuration(context.Configuration);
    config.Enrich.FromLogContext();
});

builder.Services.AddServiceBus();
builder.Services.AddConsumerBackgroundService<Program>();

var app = builder.Build();

// app.MapHealthChecks("/health", new HealthCheckOptions
// {
//     Predicate = _ => true,
//     ResponseWriter = async (context, report) =>
//     {
//         var result = new { Status = report.Status.ToString() };
//
//         context.Response.StatusCode = report.Status switch
//         {
//             HealthStatus.Healthy => 200,
//             HealthStatus.Degraded => 500,
//             HealthStatus.Unhealthy => 503,
//             _ => 200,
//         };
//
//         context.Response.ContentType = "application/json";
//         await context.Response.WriteAsync(JsonSerializer.Serialize(result));
//     }
// });

app.Run();