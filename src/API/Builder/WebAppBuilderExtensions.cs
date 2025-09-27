using MicroElements.Swashbuckle.FluentValidation.AspNetCore;
using Microsoft.OpenApi.Models;
using Serilog;
using Tb.ExceptionHandling;
using Tb.Log.RequestResponseLogging;

namespace db2api.API
{
    public static class WebAppBuilderExtensions
    {
        public static WebApplicationBuilder BuildTbApplication(this WebApplicationBuilder builder)
        {
            builder.Configuration.SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", false, true)
                .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", false, true)
                //.AddJsonFile("serilog.json", false, true)
                .AddJsonFile($"serilog.{builder.Environment.EnvironmentName}.json", false, true)
                .AddEnvironmentVariables();

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddHttpContextAccessor();

            // Fluent Validation
            builder.Services.AddFluentValidationFromApplication();
            builder.Services.ConfigureApiBehaviorOptions();

            // MediatR
            builder.Services.AddMediatRFromApplication();
            
            //RabbitMQ
            builder.Services.AddRabbitMq();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Tb Template API",
                    Description = "Tb Template Rest Service"
                });
                
                var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.swagger.xml");
                foreach (var xmlFile in xmlFiles)
                {
                    c.IncludeXmlComments(xmlFile);
                }
            });
            builder.Services.AddFluentValidationRulesToSwagger();

            // Configuring Logging
            builder.Services.AddRequestResponseLogger();
            builder.Host.UseSerilog((context, config) =>
            {
                config.ReadFrom.Configuration(context.Configuration);
                config.Enrich.FromLogContext();
            });

            builder.Services.AddApplicationDbContext();

            return builder;
        }
    }
}
