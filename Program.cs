using System;
using System.Collections.Concurrent;

public sealed class PreferencesManager
{
    private static readonly Lazy<PreferencesManager> instance =
        new Lazy<PreferencesManager>(() => new PreferencesManager());

    private readonly ConcurrentDictionary<string, object> settings =
        new ConcurrentDictionary<string, object>();

    public static PreferencesManager Instance => instance.Value;

    private PreferencesManager()
    {
        Initialize();
    }

    public void Initialize()
    {
        settings["language"] = "ru";
        settings["theme"] = "dark";
        settings["notifications"] = true;
    }

    public object GetValue(string key)
    {
        settings.TryGetValue(key, out object value);
        return value;
    }

    public void SetValue(string key, object value)
    {
        Validate(key, value);
        settings[key] = value;
    }

    private void Validate(string key, object value)
    {
        if (key == "theme")
        {
            if (value.ToString() != "dark" &&
                value.ToString() != "light")
            {
                throw new ArgumentException("Invalid theme");
            }
        }
    }

    public void Persist()
    {
        Console.WriteLine("Settings saved");
    }
}

class Program
{
    static void Main(string[] args)
    {
        PreferencesManager manager =
            PreferencesManager.Instance;

        Console.WriteLine(
            manager.GetValue("theme")
        );

        manager.SetValue("theme", "light");

        Console.WriteLine(
            manager.GetValue("theme")
        );

        manager.Persist();
    }
}