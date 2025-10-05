using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence;

public class RealEstateDbContext : DbContext
{
    public DbSet<Owner> Owners { get; set; } = null!;
    public DbSet<Property> Properties { get; set; } = null!;
    public DbSet<PropertyImage> PropertyImages { get; set; } = null!;
    public DbSet<PropertyTrace> PropertyTraces { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;

    public RealEstateDbContext(DbContextOptions<RealEstateDbContext> options)
        : base(options)
    {
        // Disable transactions for MongoDB standalone instances (not replica sets)
        Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Owner configuration
        modelBuilder.Entity<Owner>().ToCollection("owners");
        modelBuilder.Entity<Owner>().HasKey(o => o.Id);
        modelBuilder.Entity<Owner>().Property(o => o.Id).HasElementName("_id");
        modelBuilder.Entity<Owner>().Property(o => o.Name).HasMaxLength(200);
        modelBuilder.Entity<Owner>().Property(o => o.Address).HasMaxLength(500);
        modelBuilder.Entity<Owner>().Ignore(o => o.Properties);

        // Property configuration
        modelBuilder.Entity<Property>().ToCollection("properties");
        modelBuilder.Entity<Property>().HasKey(p => p.Id);
        modelBuilder.Entity<Property>().Property(p => p.Id).HasElementName("_id");
        modelBuilder.Entity<Property>().Property(p => p.Name).HasMaxLength(200);
        modelBuilder.Entity<Property>().Property(p => p.Address).HasMaxLength(500);
        modelBuilder.Entity<Property>().Property(p => p.CodeInternal).HasMaxLength(50);
        modelBuilder.Entity<Property>().Property(p => p.Price).HasPrecision(18, 2);
        modelBuilder.Entity<Property>().Ignore(p => p.Owner);
        modelBuilder.Entity<Property>().Ignore(p => p.Images);
        modelBuilder.Entity<Property>().Ignore(p => p.Traces);

        // PropertyImage configuration
        modelBuilder.Entity<PropertyImage>().ToCollection("property_images");
        modelBuilder.Entity<PropertyImage>().HasKey(pi => pi.Id);
        modelBuilder.Entity<PropertyImage>().Property(pi => pi.Id).HasElementName("_id");
        modelBuilder.Entity<PropertyImage>().Property(pi => pi.File).HasMaxLength(500);
        modelBuilder.Entity<PropertyImage>().Ignore(pi => pi.Property);

        // PropertyTrace configuration
        modelBuilder.Entity<PropertyTrace>().ToCollection("property_traces");
        modelBuilder.Entity<PropertyTrace>().HasKey(pt => pt.Id);
        modelBuilder.Entity<PropertyTrace>().Property(pt => pt.Id).HasElementName("_id");
        modelBuilder.Entity<PropertyTrace>().Property(pt => pt.Name).HasMaxLength(200);
        modelBuilder.Entity<PropertyTrace>().Property(pt => pt.Value).HasPrecision(18, 2);
        modelBuilder.Entity<PropertyTrace>().Property(pt => pt.Tax).HasPrecision(18, 2);
        modelBuilder.Entity<PropertyTrace>().Ignore(pt => pt.Property);

        // User configuration
        modelBuilder.Entity<User>().ToCollection("users");
        modelBuilder.Entity<User>().HasKey(u => u.Id);
        modelBuilder.Entity<User>().Property(u => u.Id).HasElementName("_id");
        modelBuilder.Entity<User>().Property(u => u.Username).HasMaxLength(50);
        modelBuilder.Entity<User>().Property(u => u.Email).HasMaxLength(100);
        modelBuilder.Entity<User>().Property(u => u.Name).HasMaxLength(100);
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
    }
}
