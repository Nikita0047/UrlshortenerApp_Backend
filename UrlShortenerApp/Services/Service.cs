
using System;
using System.Linq;
using UrlShortenerApp.Data;
using UrlShortenerApp.Models;
namespace UrlShortenerApp.Services
{
    public class Service : IService
    {
        private readonly AppDbContext _context;
        private object dto;

        public Service(AppDbContext context)
        {
            _context = context;
        }

        public Task<ShortUrl> CreateshorturlAsync(string originalUrl)
        {
            if (string.IsNullOrEmpty(originalUrl))
            {
                throw new ArgumentException("Original URL cannot be null or empty.", nameof(originalUrl));
            }
            var shortUrl = new ShortUrl
            {
                OriginalUrl = originalUrl,
                ShortCode = GenerateShortCodeAsync().Result,
                CreatedAt = DateTime.UtcNow
            };
            _context.ShortUrls.Add(shortUrl);
            _context.SaveChanges();
            return Task.FromResult(shortUrl);
        }
        public Task<string> GetOriginalUrlAsync(string shorturl)
        {
           var shortUrl = _context.ShortUrls.FirstOrDefault(s => s.ShortCode == shorturl);
            if (shortUrl == null)
            {
                throw new KeyNotFoundException("Short URL not found.");
            }
            return Task.FromResult(shortUrl.OriginalUrl);
        }

        public Task<string> GenerateShortCodeAsync()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var shortCode = new char[6];
            for (int i = 0; i < shortCode.Length; i++)
            {
                shortCode[i] = chars[Random.Shared.Next(chars.Length)];
            }
            return Task.FromResult(new string(shortCode));
        }
    }
}
