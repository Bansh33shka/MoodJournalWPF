using System.IO;
using System.Text.Json;
using MoodJournalWpf;

namespace MoodJournalWpf.Services;

/// <summary>Простое локальное хранилище записей (JSON-файл).</summary>
public class DbService
{
    private readonly string _path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "moodjournal.json");
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public List<MainWindow.MoodEntry> GetAllEntries()
    {
        if (!File.Exists(_path))
            return new List<MainWindow.MoodEntry>();

        try
        {
            string json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<List<MainWindow.MoodEntry>>(json, _options)
                   ?? new List<MainWindow.MoodEntry>();
        }
        catch
        {
            return new List<MainWindow.MoodEntry>();
        }
    }

    public void SaveEntry(MainWindow.MoodEntry entry)
    {
        var all = GetAllEntries();
        entry.Id = all.Count == 0 ? 1 : all.Max(e => e.Id) + 1;
        all.Add(entry);
        File.WriteAllText(_path, JsonSerializer.Serialize(all, _options));
    }
}