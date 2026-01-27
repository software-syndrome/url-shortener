using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Models;
using UrlShortener.Services;

namespace UrlShortener.Controllers;

[ApiController]
public class UrlController(IUrlService urlShortener, IConfiguration configuration) : ControllerBase
{
    [HttpPost("api/urls")]
    public async Task<IActionResult> Post([FromBody] UrlRequest request)
    {
        if (request == null || string.IsNullOrEmpty(request.LongUrl))
        {
            return BadRequest("Invalid request payload.");
        }

        // Process the URL as needed
        var processedUrl = await urlShortener.ShortenUrl(request.LongUrl);
        var baseUrl = configuration["BaseUrl"];

        return Ok(new UrlResponse
        {
            ShortUrl = $"{baseUrl}/{processedUrl}"
        });
    }
}

