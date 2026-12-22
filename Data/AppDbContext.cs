using Microsoft.EntityFrameworkCore;
using MoodJournalWpf.Models;

namespace MoodJournalWpf.Data;

/// <summary>Контекст базы данных дневника настроения.</summary>
public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<MoodEntry> MoodEntries => Set<MoodEntry>();
    public DbSet<Activity> Activities => Set<Activity>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=moodjournal.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MoodEntry>()
            .HasMany(e => e.AssociatedActivities)
            .WithMany();
    }
}