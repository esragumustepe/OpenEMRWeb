using Microsoft.EntityFrameworkCore;
using OpenEMRWeb.Models;

namespace OpenEMRWeb.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Bağlantı cümlesi aynı kalabilir
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=OpenEMRWebDb;Trusted_Connection=True;");
        }
    }
}
