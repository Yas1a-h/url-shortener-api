using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.DTOs;
using UrlShortener.Models;
using UrlShortener.Services;

namespace UrlShortener.Controllers;

[ApiController]
[Route("[controller]")]
public class UrlController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ShortCodeGenerator _generator;
    
    public UrlController(AppDbContext context)
    {
        _context = context;
        _generator = new ShortCodeGenerator();
    }
    [HttpPost("shorten")]
    public async Task<IActionResult> ShortenUrl([FromBody] CreateShortUrlRequest request)
    {
        string code;

        if (!string.IsNullOrEmpty(request.CustomCode))
        {
            var existing = await _context.Urls
                .AnyAsync(u => u.ShortCode == request.CustomCode);

            if (existing)
            {
                return BadRequest("Custom code already in use");
            }

            code = request.CustomCode;
        }
        else
        {
            code = _generator.Generate();
        }

        var url = new ShortUrl
        {
            OriginalUrl = request.Url,
            ShortCode = code
        };

        _context.Urls.Add(url);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            shortCode = code
        });
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> RedirectToUrl(string code)
    {
        var url = await _context.Urls
            .FirstOrDefaultAsync(u => u.ShortCode == code);

        if (url == null)
        {
            return NotFound();
        }

        if (url.ExpiresAt != null && url.ExpiresAt < DateTime.UtcNow)
        {
            return BadRequest ("Link expired");
        }
        url.Clicks++;

        await _context.SaveChangesAsync();

        return Redirect(url.OriginalUrl);
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var urls = await _context.Urls
            .Select(u => new
            {
                u.ShortCode,
                u.OriginalUrl,
                u.Clicks,
                u.CreatedAt
            })
            .ToListAsync();

        return Ok(urls);
    }

    [HttpGet("stats/{code}")]
    public async Task<IActionResult> GetStats(string code)
    {
        var url = await _context.Urls
            .FirstOrDefaultAsync(u => u.ShortCode == code);

        if (url == null)
            return NotFound();

        return Ok(new
        {
            url.OriginalUrl,
            url.ShortCode,
            url.Clicks,
            url.CreatedAt,
            url.ExpiresAt
        });
    }


}
