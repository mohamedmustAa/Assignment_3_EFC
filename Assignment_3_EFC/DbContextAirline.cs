using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AirlineSystem.Models;
using Microsoft.EntityFrameworkCore;
namespace Assignment_3_EFC
{
    internal class DbContextAirline  : DbContext
    {
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<AirlinePhone> AirlinePhones { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Flight> Flights { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.;Database=AirlineDb;Trusted_Connection=true;TrustServerCertificate=true;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships
            modelBuilder.Entity<Airline>()
                .HasMany(a => a.Phones)
                .WithOne(p => p.Airline)
                .HasForeignKey(p => p.AirlineId);

            modelBuilder.Entity<Airline>()
                .HasMany(a => a.Aircrafts)
                .WithOne(ac => ac.Airline)
                .HasForeignKey(ac => ac.AirlineId);

            modelBuilder.Entity<Airline>()
                .HasMany(a => a.Transactions)
                .WithOne(t => t.Airline)
                .HasForeignKey(t => t.AirlineId);

            modelBuilder.Entity<Airline>()
                .HasMany(a => a.Employees)
                .WithOne(e => e.Airline)
                .HasForeignKey(e => e.AirlineId);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.Route)
                .WithMany(r => r.Flights)
                .HasForeignKey(f => f.RouteId);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.Aircraft)
                .WithMany(a => a.Flights)
                .HasForeignKey(f => f.AircraftId);
        }
    }
}
