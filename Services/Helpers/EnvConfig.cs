using System.Reflection;

namespace organization_app_starter_maui.Services.Helpers;

/// <summary>Ports `lib/core/config/app_config.dart` — loads .env from embedded
/// resource and exposes platform-specific app keys.</summary>
public static class EnvConfig
{
    private static readonly Dictionary<string, string> _vars = new(StringComparer.OrdinalIgnoreCase);

    static EnvConfig()
    {
        Load();
    }

    private static void Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(".env");
        if (stream is null)
            return;

        using var reader = new StreamReader(stream);
        while (reader.ReadLine() is { } line)
        {
            var trimmed = line.Trim();
            if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith('#'))
                continue;

            var eqIndex = trimmed.IndexOf('=');
            if (eqIndex <= 0)
                continue;

            var key = trimmed[..eqIndex].Trim();
            var value = trimmed[(eqIndex + 1)..].Trim();
            _vars[key] = value;
        }
    }

    public static string Get(string key, string fallback = "") =>
        _vars.TryGetValue(key, out var value) ? value : fallback;

    public static string AppKey
    {
        get
        {
#if ANDROID
            return Get("APPAMBIT_KEY_ANDROID");
#elif IOS || MACCATALYST
            return Get("APPAMBIT_KEY_IOS");
#else
            return Get("APPAMBIT_KEY_IOS");
#endif
        }
    }
}
