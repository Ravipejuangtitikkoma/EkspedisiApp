using EkspedisiApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EkspedisiApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Courier> Couriers { get; set; }
        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<User> Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Server=. artinya memanggil SQL Server di komputer lokalmu
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=EkspedisiProvinsiDb;Trusted_Connection=True;TrustServerCertificate=True;");

        }
    }
}
