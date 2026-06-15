using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace probnik.Models
{
    public class ProbnikContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Tovar> Tovars { get; set; }
        public DbSet<Punkt> Punkt { get; set; }
        public DbSet<Status> Status { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Probnik;Trusted_Connection=True;TrustServerCertificate=True;");


            //optionsBuilder.UseSqlServer(
            //@"Server=(localdb)\mssqllocaldb;
            //Database=Demo2026v5;
            //Trusted_Connection=True;
            //TrustServerCertificate=True;");
        }
        public ProbnikContext()
        {
            Database.EnsureCreated();
        }
    }
}
