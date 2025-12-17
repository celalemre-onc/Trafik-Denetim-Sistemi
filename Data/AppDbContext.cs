// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using Proje455_1.Models;
using System.Collections.Generic;
using System.Reflection.Emit;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Penalty> Penalties { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Plaka benzersiz olsun (Aynı plakalı iki araç kaydedilemesin)
        modelBuilder.Entity<Driver>()
            .HasIndex(d => d.LicensePlate)
            .IsUnique();

        base.OnModelCreating(modelBuilder);
    }
}