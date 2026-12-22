using Microsoft.EntityFrameworkCore;
using MoodJournalWpf.Data;
using MoodJournalWpf.Models;

namespace MoodJournalWpf.Services;

/// <summary>Фасад для работы с БД (паттерн Facade).</summary>
public class DatabaseManager
{
    private readonly AppDbContext _context = new();

    public void SaveMoodEntry(MoodEntry entry)
    {
        _context.MoodEntries.Add(entry);
        _context.SaveChanges();
    }

    public List<MoodEntry> GetAllEntries() =>
        _context.MoodEntries.Include(e => e.AssociatedActivities).ToList();

    public bool VerifyUser(string login, string passwordHash) =>
        _context.Users.Any(u => u.Login == login && u.PasswordHash == passwordHash);
}