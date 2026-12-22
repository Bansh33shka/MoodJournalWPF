using MoodJournalWpf.Models;

namespace MoodJournalWpf.Services;

/// <summary>Расчёт аналитики по записям.</summary>
public class AnalyticsEngine
{
    public double CalculateAverage(IEnumerable<MoodEntry> entries)
    {
        var list = entries.ToList();
        return list.Count == 0 ? 0 : list.Average(e => e.MoodScore);
    }

    public DateTime? GetBestDay(IEnumerable<MoodEntry> entries)
    {
        return entries
            .GroupBy(e => e.RecordDateTime.Date)
            .OrderByDescending(g => g.Average(e => e.MoodScore))
            .Select(g => (DateTime?)g.Key)
            .FirstOrDefault();
    }

    public string? GetTopActivity(IEnumerable<MoodEntry> entries)
    {
        return entries
            .SelectMany(e => e.AssociatedActivities)
            .GroupBy(a => a.ActivityName)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefault();
    }
}