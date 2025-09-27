using Microsoft.EntityFrameworkCore;
using Db2Api.Application;
using Tb.Database.EntityFramework;
using Db2Api.Infrastructure;

namespace Microsoft.Extensions.DependencyInjection
{
    public class TemplateDbContext : DefaultDbContext
    {
        public TemplateDbContext(DbContextOptions options) : base(options)
        {
            Database.EnsureCreated();
        }
    }

    public static class InfrastructureServiceCollectionExtension
    {
        public static IServiceCollection AddApplicationDbContext(this IServiceCollection services)
        {
            services.AddRdbmsDataStore();

            services.AddAuditableEntityInterceptor();
            services.AddSaveAuditRecordInterceptor();
            services.AddSoftDeleteInterceptor();

            // todo: change this deep freeze mode
            return services.AddDbContext<IContext, TemplateDbContext>((sp, options) =>
            {
                // relational databases
                // var config = sp.GetRequiredService<IConfiguration>();
                // options.UseSqlServer(config.GetConnectionString("Default"));

                options.UseInMemoryDatabase(databaseName: "test_database")
                    .AddInterceptors(sp.GetService<AuditableEntitiesInterceptor>()!,
                        sp.GetService<SoftDeleteInterceptor>()!, sp.GetService<SaveAuditRecordInterceptor>()!);
            });
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services) =>
            services.AddScoped<ISampleRepository, SampleRepository>();
    }
}