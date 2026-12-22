using System.IO;
using System.Text.Json;

namespace MoodJournalWpf.Services;

/// <summary>Простая авторизация через локальный JSON-файл.</summary>
public class AuthService
{
    private readonly string _path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public bool Login(string login, string password)
    {
        if (!File.Exists(_path)) return false;
        var users = JsonSerializer.Deserialize<List<UserRecord>>(File.ReadAllText(_path), _options) ?? new();
        return users.Any(u => u.Login == login && u.Password == password);
    }

    public void Register(string login, string password)
    {
        var users = File.Exists(_path)
            ? JsonSerializer.Deserialize<List<UserRecord>>(File.ReadAllText(_path), _options) ?? new()
            : new List<UserRecord>();

        users.Add(new UserRecord { Login = login, Password = password });
        File.WriteAllText(_path, JsonSerializer.Serialize(users, _options));
    }

    private sealed class UserRecord
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
    }
}