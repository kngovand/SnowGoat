using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SnowGoat.web.Models;

namespace SnowGoat.web.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }
        public DbSet<Resort> Resorts { get; set; }
        public DbSet<WeatherConditions> WeatherConditions { get; set; }
        public DbSet<LiftDetails> LiftDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WeatherConditions>()
                .HasOne(weather => weather.Resort)
                .WithMany()
                .HasForeignKey(weather => weather.ResortId);

            modelBuilder.Entity<LiftDetails>()
                .HasOne(lift => lift.Resort)
                .WithMany()
                .HasForeignKey(lift => lift.ResortId);
        }
    }
}