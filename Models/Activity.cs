namespace MoodJournalWpf.Models;

/// <summary>Активность (тег дня).</summary>
public class Activity
{
    public int ActivityId { get; set; }
    public string ActivityName { get; set; } = string.Empty;

    public string GetInfo() => ActivityName;
}