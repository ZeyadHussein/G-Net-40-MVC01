using MCV0001.Models;
using Microsoft.EntityFrameworkCore;

namespace MCV0001.DbContexts
{
    public class GYMDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=GYMDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Plan> Plans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Plan>(new MVC0001.Configurations.PlanConfigurations());
        }
    }
}
