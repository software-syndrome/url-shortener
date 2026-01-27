using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.Services;

namespace UrlShortener;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUrlShortener(this IServiceCollection services)
    {
        services.AddScoped<IUrlService, UrlService>();
        services.Decorate<IUrlService, CachedUrlService>();
        return services;
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }   
}