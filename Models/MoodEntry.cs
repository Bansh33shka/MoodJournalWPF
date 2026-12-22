namespace MoodJournalWpf.Models;

/// <summary>Запись о настроении.</summary>
public class MoodEntry
{
    public int EntryId { get; set; }
    public int UserId { get; set; }
    public int MoodScore { get; set; }
    public DateTime RecordDateTime { get; set; }
    public string TextComment { get; set; } = string.Empty;

    public List<Activity> AssociatedActivities { get; set; } = new();

    public void AddActivity(Activity activity)
    {
        if (!AssociatedActivities.Contains(activity))
            AssociatedActivities.Add(activity);
    }

    public void RemoveActivity(Activity activity) => AssociatedActivities.Remove(activity);
}