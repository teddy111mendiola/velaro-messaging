using System;
using Microsoft.Extensions.DependencyInjection;

namespace Velaro.Messaging.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AllowLazy<TService>(this IServiceCollection services)
        {
            services.AddTransient(provider => new Lazy<TService>(provider.GetService<TService>));
            return services;
        }
    }
}