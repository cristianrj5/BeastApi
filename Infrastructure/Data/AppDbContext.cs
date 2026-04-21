using Microsoft.Data.SqlClient;
using BestiaryApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BestiaryApi.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
             : base(options) { }

      public DbSet<Beast> Beasts { get; set;}
        public DbSet<BeastDetail> BeastDetails { get; set;}
    }
}
