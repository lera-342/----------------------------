using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DAL
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDB(this IServiceCollection services, string connectionString)
        {

            services.AddDbContext<basegEntities>(opt => { opt.UseNpgsql(connectionString); opt.UseCamelCaseNamingConvention(); });
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
        public static IServiceCollection AddMongoDB(this IServiceCollection services, string connectionString)
        {
            // регистр контекст Mongo
            services.AddSingleton<MongoContext>(new MongoContext(connectionString));

            // регистр UnitOfWork для Mongo
            services.AddScoped<IUnitOfWork, MongoUnitOfWork>();

            return services;
        }


    }
}
