using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;

namespace UrlShortener.Services;

public interface IUrlService
{
    Task<string> ShortenUrl(string originalUrl);
    Task<string?> GetLongUrlAsync(string shortCode);
}

public class UrlService(AppDbContext dbContext) : IUrlService
{
    public async Task<string> ShortenUrl(string originalUrl)
    {
        var entity = new ShortUrl
        {
            LongUrl = originalUrl,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.ShortUrls.Add(entity);
        await dbContext.SaveChangesAsync();

        entity.ShortCode = Base62Encoder.Encode(entity.Id);
        await dbContext.SaveChangesAsync();

        return entity.ShortCode;
    }

    public async Task<string?> GetLongUrlAsync(string shortCode)
    {
        var entity = await dbContext.ShortUrls
            .FirstOrDefaultAsync(s => s.ShortCode == shortCode);

        return entity?.LongUrl;
    }
}