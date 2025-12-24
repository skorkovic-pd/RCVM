using System.Reflection;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using RedCross.Application.Data;

namespace RedCross.Application.Common.Mapping;

public static class MapsterConfiguration
{
    public static void AddMapster(this IServiceCollection services)
    {
        var typeAdapterConfig = TypeAdapterConfig.GlobalSettings;
        Assembly applicationAssembly = typeof(IApplicationDbContext).Assembly;
        typeAdapterConfig.Scan(applicationAssembly);
    }

    public static Mapper GetMapper()
    {
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(typeof(IApplicationDbContext).Assembly);
        return new Mapper(config);
    }
}