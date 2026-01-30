using AssetManager.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AssetManager.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets for all entities
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Domain.Entities.Environment> Environments => Set<Domain.Entities.Environment>();
    public DbSet<AssetType> AssetTypes => Set<AssetType>();
    public DbSet<AttributeDefinition> AttributeDefinitions => Set<AttributeDefinition>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetValue> AssetValues => Set<AssetValue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Customer entity
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            // One Customer has Many Environments
            entity.HasMany(e => e.Environments)
                .WithOne(e => e.Customer)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Environment entity
        modelBuilder.Entity<Domain.Entities.Environment>(entity =>
        {
            entity.HasKey(e => e.Id);

            // One Environment has Many Assets
            entity.HasMany(e => e.Assets)
                .WithOne(e => e.Environment)
                .HasForeignKey(e => e.EnvironmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure AssetType entity
        modelBuilder.Entity<AssetType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();

            // One AssetType has Many AttributeDefinitions
            entity.HasMany(e => e.AttributeDefinitions)
                .WithOne(e => e.AssetType)
                .HasForeignKey(e => e.AssetTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            // One AssetType has Many Assets
            entity.HasMany(e => e.Assets)
                .WithOne(e => e.AssetType)
                .HasForeignKey(e => e.AssetTypeId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deletion if Assets exist
        });

        // Configure AttributeDefinition entity
        modelBuilder.Entity<AttributeDefinition>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            // Composite unique index: AssetTypeId + Name
            entity.HasIndex(e => new { e.AssetTypeId, e.Name }).IsUnique();

            // One AttributeDefinition has Many AssetValues
            entity.HasMany(e => e.AssetValues)
                .WithOne(e => e.AttributeDefinition)
                .HasForeignKey(e => e.AttributeDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Asset entity
        modelBuilder.Entity<Asset>(entity =>
        {
            entity.HasKey(e => e.Id);

            // One Asset has Many AssetValues
            entity.HasMany(e => e.AssetValues)
                .WithOne(e => e.Asset)
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure AssetValue entity
        modelBuilder.Entity<AssetValue>(entity =>
        {
            entity.HasKey(e => e.Id);

            // Composite unique index: AssetId + AttributeDefinitionId
            // Each asset can only have one value per attribute definition
            entity.HasIndex(e => new { e.AssetId, e.AttributeDefinitionId }).IsUnique();
        });
    }
}
