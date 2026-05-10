using UrlShortenerApp.Models;

namespace UrlShortenerApp.Services
{
    public interface IService
    {
       public Task<ShortUrl> CreateshorturlAsync(string originalUrl);
       
       public Task<string> GetOriginalUrlAsync(string shorturl);

    }
}
