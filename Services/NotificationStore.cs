using Newtonsoft.Json;
using organization_app_starter_maui.Models;
using organization_app_starter_maui.Services.Helpers;

namespace organization_app_starter_maui.Services;

/// <summary>Ports `src/services/NotificationDB.ts` — stores notifications locally
/// as a JSON file instead of cloud DBaaS.</summary>
public class NotificationStore
{
    private const string FileName = "notifications.json";
    private readonly SemaphoreSlim _lock = new(1, 1);
    private List<StoredNotification> _cache = new();
    private bool _ready;

    private static string FilePath => Path.Combine(FileSystem.AppDataDirectory, FileName);

    private async Task InitAsync()
    {
        if (_ready)
            return;

        try
        {
            if (File.Exists(FilePath))
            {
                var json = await File.ReadAllTextAsync(FilePath);
                _cache = JsonConvert.DeserializeObject<List<StoredNotification>>(json) ?? new();
            }
        }
        catch
        {
            _cache = new();
        }

        _ready = true;
    }

    private async Task PersistAsync()
    {
        try
        {
            var json = JsonConvert.SerializeObject(_cache);
            await File.WriteAllTextAsync(FilePath, json);
        }
        catch { }
    }

    private static string BuildSignature(string? title, string? body, string? imageUrl, IDictionary<string, string>? data)
    {
        var sortedData = new Newtonsoft.Json.Linq.JObject();
        foreach (var key in (data ?? new Dictionary<string, string>()).Keys.OrderBy(k => k, StringComparer.Ordinal))
            sortedData[key] = data![key];

        var payload = new Newtonsoft.Json.Linq.JObject
        {
            ["title"] = title,
            ["body"] = body,
            ["imageUrl"] = imageUrl,
            ["data"] = sortedData,
        };

        return payload.ToString(Formatting.None);
    }

    public async Task SaveAsync(string? title, string? body, string? imageUrl, IDictionary<string, string>? data, string source, long? receivedAt = null)
    {
        await _lock.WaitAsync();
        try
        {
            await InitAsync();

            data ??= new Dictionary<string, string>();
            var signature = BuildSignature(title, body, imageUrl, data);

            var received = receivedAt ?? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            var existing = NotificationDedup.FindExisting(_cache, signature, source, received);
            if (existing is not null)
            {
                if (source == NotificationSource.Opened && !existing.IsRead)
                {
                    existing.IsRead = true;
                    await PersistAsync();
                }
                return;
            }

            var id = $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}-{Guid.NewGuid():N}"[..21];

            _cache.Insert(0, new StoredNotification
            {
                Id = id,
                Title = title,
                Body = body,
                ImageUrl = imageUrl,
                Data = new Dictionary<string, string>(data),
                ReceivedAt = received,
                IsRead = source == NotificationSource.Opened,
                Source = source,
                Signature = signature,
            });

            await PersistAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<List<StoredNotification>> GetAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            await InitAsync();
            return _cache.OrderByDescending(n => n.ReceivedAt).ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task MarkReadAsync(string id)
    {
        await _lock.WaitAsync();
        try
        {
            await InitAsync();
            var notification = _cache.FirstOrDefault(n => n.Id == id);
            if (notification is not null)
            {
                notification.IsRead = true;
                await PersistAsync();
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task MarkAllReadAsync()
    {
        await _lock.WaitAsync();
        try
        {
            await InitAsync();
            foreach (var n in _cache)
                n.IsRead = true;
            await PersistAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task ClearAsync()
    {
        await _lock.WaitAsync();
        try
        {
            _cache.Clear();
            await PersistAsync();
        }
        finally
        {
            _lock.Release();
        }
    }
}
