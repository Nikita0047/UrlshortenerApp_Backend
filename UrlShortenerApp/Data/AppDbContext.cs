using Microsoft.EntityFrameworkCore;

namespace UrlShortenerApp.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Models.ShortUrl> ShortUrls { get; set; }
    }
}
