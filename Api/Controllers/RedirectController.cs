using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Models;
using UrlShortener.Services;

namespace UrlShortener.Controllers;

[ApiController]
[Route("")]
public class RedirectController(IUrlService urlShortener) : ControllerBase
{
    [HttpGet("{shortUrl}")]
    public async Task<IActionResult> Get([FromRoute] string shortUrl)
    {
        var originalUrl = await urlShortener.GetLongUrlAsync(shortUrl);
        if (originalUrl == null)
        {
            return NotFound("Short URL not found.");
        }

        return Redirect(originalUrl);
    }
}

