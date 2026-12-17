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

    }
}
