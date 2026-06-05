using System.Text.Json;
using playground_anon.Data;
using playground_anon.Models;

namespace playground_anon.Services;

public class DataSyncService
{
    private readonly AppDbContext _db;
    private readonly string _syncFolder;

    public DataSyncService()
    {
        _db = new AppDbContext();
        _syncFolder = Path.Combine(FileSystem.AppDataDirectory, "sync");
        Directory.CreateDirectory(_syncFolder);
    }

    public async Task<string> ExportDataAsync()
    {
        try
        {
            var users = _db.Users.ToList();
            var questions = _db.Questions.ToList();
            var answers = _db.Answers.ToList();
            var likes = _db.Likes.ToList();
            var follows = _db.Follows.ToList();

            var data = new
            {
                Version = "1.0",
                ExportDate = DateTime.UtcNow,
                Users = users,
                Questions = questions,
                Answers = answers,
                Likes = likes,
                Follows = follows
            };

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            var fileName = $"backup_{DateTime.UtcNow:yyyyMMdd_HHmmss}.json";
            var filePath = Path.Combine(_syncFolder, fileName);

            await File.WriteAllTextAsync(filePath, json);
            return filePath;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Export error: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> ImportDataAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath)) return false;

            var json = await File.ReadAllTextAsync(filePath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var users = JsonSerializer.Deserialize<List<User>>(
                root.GetProperty("Users").GetRawText());
            var questions = JsonSerializer.Deserialize<List<Question>>(
                root.GetProperty("Questions").GetRawText());
            var answers = JsonSerializer.Deserialize<List<Answer>>(
                root.GetProperty("Answers").GetRawText());
            var likes = JsonSerializer.Deserialize<List<Like>>(
                root.GetProperty("Likes").GetRawText());
            var follows = JsonSerializer.Deserialize<List<Follow>>(
                root.GetProperty("Follows").GetRawText());

            // Merge logic - avoid duplicates
            foreach (var user in users ?? new())
            {
                var existing = _db.Users.FirstOrDefault(u => u.Username == user.Username);
                if (existing == null)
                {
                    _db.Users.Add(user);
                }
            }

            foreach (var question in questions ?? new())
            {
                var existing = _db.Questions.FirstOrDefault(q => q.Id == question.Id);
                if (existing == null)
                {
                    _db.Questions.Add(question);
                }
            }

            foreach (var answer in answers ?? new())
            {
                var existing = _db.Answers.FirstOrDefault(a => a.Id == answer.Id);
                if (existing == null)
                {
                    _db.Answers.Add(answer);
                }
            }

            foreach (var like in likes ?? new())
            {
                var existing = _db.Likes.FirstOrDefault(l => l.Id == like.Id);
                if (existing == null)
                {
                    _db.Likes.Add(like);
                }
            }

            foreach (var follow in follows ?? new())
            {
                var existing = _db.Follows.FirstOrDefault(f => f.Id == follow.Id);
                if (existing == null)
                {
                    _db.Follows.Add(follow);
                }
            }

            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Import error: {ex.Message}");
            return false;
        }
    }

    public List<string> GetAvailableBackups()
    {
        return Directory.GetFiles(_syncFolder, "backup_*.json")
            .OrderByDescending(f => File.GetLastWriteTime(f))
            .ToList();
    }

    public async Task<bool> DeleteBackupAsync(string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }
}
