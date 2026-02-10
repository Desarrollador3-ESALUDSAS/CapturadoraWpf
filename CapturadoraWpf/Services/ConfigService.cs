using System.IO;
using System.Text.Json;

public static class ConfigService
{
    private static readonly string _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", "appsettings.json");

    public static AppConfig Load()
    {
        if (!File.Exists(_configPath))
        { 
            return new AppConfig();
        }

        var json = File.ReadAllText(_configPath);
        return JsonSerializer.Deserialize<AppConfig>(json)!;
    }

    public static void Save(AppConfig config)
    {
        var json = JsonSerializer.Serialize(config, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        Directory.CreateDirectory(Path.GetDirectoryName(_configPath)!);
        File.WriteAllText(_configPath, json);
    }
}
