using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrlShortenerApp.Models;
using UrlShortenerApp.Services;

namespace UrlShortenerApp.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class UrlShortenerController : ControllerBase
    {
        private readonly IService _service;
        public UrlShortenerController(IService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok("Working");
        }

        [HttpPost("shorten")]
        public async Task<IActionResult> ShortenUrl([FromBody]ShortUrlDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Url))
            {
                return BadRequest("URL is required.");
            }
            var shortUrl = await _service.CreateshorturlAsync(dto.Url);
            return Ok(new { ShortCode = shortUrl.ShortCode });
        }

        [HttpGet("{shortCode?}")]
        public async Task<IActionResult> GetOriginalUrl(string shortCode)
        {
            if (string.IsNullOrEmpty(shortCode))
            {
                return Ok("No short code for Null string.");
            }
            try
            {
                var originalUrl = await _service.GetOriginalUrlAsync(shortCode);
                return Redirect(originalUrl);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Short URL not found.");
            }
        }
    }
}
