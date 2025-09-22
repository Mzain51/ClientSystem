using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using ClientSystem.Models;

namespace ClientSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {

        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Invoice> Invoices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // prevent duplicates: one invoice per client per month/year
            modelBuilder.Entity<Invoice>()
                .HasIndex(i => new { i.ClientId, i.PeriodMonth, i.PeriodYear })
                .IsUnique();
        }

    }
}