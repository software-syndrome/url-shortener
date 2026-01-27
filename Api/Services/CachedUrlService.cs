using Microsoft.Extensions.Caching.Memory;

namespace UrlShortener.Services;

public class CachedUrlService(IUrlService innerService, IMemoryCache cache) : IUrlService
{
    public async Task<string?> GetLongUrlAsync(string shortCode)
    {
        if (cache.TryGetValue(shortCode, out string? longUrl))
        {
            return longUrl;
        }

        longUrl = await innerService.GetLongUrlAsync(shortCode);
        if (longUrl != null)
        {
            cache.Set(shortCode, longUrl, TimeSpan.FromHours(1));
        }

        return longUrl;
    }

    public async Task<string> ShortenUrl(string originalUrl)
    {
        return await innerService.ShortenUrl(originalUrl);
    }
}