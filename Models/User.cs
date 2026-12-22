namespace MoodJournalWpf.Models;

/// <summary>Пользователь дневника.</summary>
public class User
{
    public int UserId { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Проверка учётных данных.</summary>
    public bool ValidateCredentials(string login, string passwordHash) =>
        Login == login && PasswordHash == passwordHash;
}