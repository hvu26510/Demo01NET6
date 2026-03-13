using Demo01NET6.Controllers;
using Microsoft.EntityFrameworkCore;

namespace Demo01NET6.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }  
        
        public DbSet<XeHoi> xehois { get; set; }
    }
}
