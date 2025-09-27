using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FluentValidation;
using FluentValidation.AspNetCore;
using Tb.Queue.RabbitMQ;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ApplicationServiceCollectionExtension
    {
        public static IServiceCollection AddMediatRFromApplication(this IServiceCollection services)
        {
            return services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        }

        public static IServiceCollection AddFluentValidationFromApplication(this IServiceCollection services)
        {
            return services.AddFluentValidationAutoValidation()
                .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public static IServiceCollection AddRabbitMq(this IServiceCollection services)
        {
            return services.AddServiceBus()
                .AddPublisher();
        }
    }
}