using Microsoft.EntityFrameworkCore;
using SmartX.Api.Models;
using System.Reflection.Emit;

namespace SmartX.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Sensor> Sensors => Set<Sensor>();
    public DbSet<TelemetryRecord> TelemetryRecords => Set<TelemetryRecord>();
    public DbSet<MediaAttachment> MediaAttachments => Set<MediaAttachment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sensor>()
            .HasIndex(s => s.MacAddress)
            .IsUnique();

        modelBuilder.Entity<Sensor>()
            .HasMany(s => s.MediaAttachments)
            .WithOne()
            .HasForeignKey(m => m.SensorId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TelemetryRecord>()
            .HasIndex(t => t.SensorId);
    }
}