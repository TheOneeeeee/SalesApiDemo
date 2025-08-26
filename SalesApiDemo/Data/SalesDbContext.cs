using Microsoft.EntityFrameworkCore;
using SalesApiDemo.Models;

namespace SalesApiDemo.Data
{
    public class SalesDbContext : DbContext
    {
        public SalesDbContext(DbContextOptions<SalesDbContext> options) : base(options) { }

        public DbSet<Sale> Sales { get; set; }  
    }
}
