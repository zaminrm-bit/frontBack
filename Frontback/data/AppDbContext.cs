using frontBack.Models;
using Microsoft.EntityFrameworkCore;

namespace frontBack.data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
           public DbSet<Slider> Sliders { get; set; }
    }
}
