using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace BLL
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBLLServices(this IServiceCollection services)
        {

            services.AddScoped<IClientService, clientservices>();
            services.AddScoped<ISubscriptionService, subscriptionservices>();
            return services;
        }
    }
}
