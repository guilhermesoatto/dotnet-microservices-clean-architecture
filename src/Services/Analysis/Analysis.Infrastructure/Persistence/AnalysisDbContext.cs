using Microsoft.EntityFrameworkCore;
using Analysis.Domain.Entities;
using System.Text.Json;

namespace Analysis.Infrastructure.Persistence;

public class AnalysisDbContext : DbContext
{
    public AnalysisDbContext(DbContextOptions<AnalysisDbContext> options)
        : base(options)
    {
    }

    public DbSet<AnalysisResult> AnalysisResults => Set<AnalysisResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AnalysisResult>(entity =>
        {
            entity.ToTable("AnalysisResults");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.TelemetryEventId).IsRequired();
            entity.Property(e => e.EventType).IsRequired().HasMaxLength(100);
            entity.Property(e => e.AnalysisType).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Result).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.ProcessedAt).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();

            entity.Property(e => e.Metrics)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions?)null) ?? new Dictionary<string, string>()
                );

            entity.HasIndex(e => e.TelemetryEventId);
            entity.HasIndex(e => e.EventType);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.ProcessedAt);
        });
    }
}
