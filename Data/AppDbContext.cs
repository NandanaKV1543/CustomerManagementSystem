using Microsoft.EntityFrameworkCore;
using CustomerManagementSystem.Model;

namespace CustomerManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-7PKC6ND;Database=customerdb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}