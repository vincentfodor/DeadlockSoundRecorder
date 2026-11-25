using Newtonsoft.Json;
using System;
using System.IO;

public sealed class ConfigManager
{
    public static ConfigManager Instance { get; } = new ConfigManager();

    private readonly string configPath;

    public AppConfig Config { get; private set; }

    private ConfigManager()
    {
        configPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "config.json"
        );

        Load();
    }

    public void Load()
    {
        if (File.Exists(configPath))
        {
            string json = File.ReadAllText(configPath);
            Config = JsonConvert.DeserializeObject<AppConfig>(json)
                     ?? new AppConfig();
        }
        else
        {
            Config = new AppConfig();
            Save();
        }
    }

    public void Save()
    {
        string json = JsonConvert.SerializeObject(
            Config,
            Formatting.Indented
        );

        File.WriteAllText(configPath, json);
    }
}