using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RedCross.Application.Common.Behaviors;
using RedCross.Application.Common.Interfaces.Services;
using RedCross.Application.Common.Mapping;
using RedCross.Application.Services;

namespace RedCross.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
            config.AddOpenBehavior(typeof(LoggingBehavior<,>));
        });
        
        // Domain services
        services.AddScoped<IVolunteerService, VolunteerService>();
        
        return services;
    }
}