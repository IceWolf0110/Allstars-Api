namespace Launcher;

public static class AppConfig
{
    private static readonly string ConfigPath =
        Path.Combine(AppContext.BaseDirectory, "launcher.ini");

    public static bool ConsoleEnabled { get; set; } = true;

    public static string? WarcraftPath { get; set; }

    public static string? WarcraftArguments { get; set; }

    public static void Load()
    {
        var configChanged = false;

        if (!File.Exists(ConfigPath))
        {
            ConsoleEnabled = true;
            WarcraftPath = null;
            WarcraftArguments = null;

            Save();
            return;
        }

        try
        {
            var consoleEnabledFound = false;
            var pathFound = false;
            var argumentsFound = false;

            string? section = null;

            foreach (var line in File.ReadLines(ConfigPath))
            {
                var value = line.Trim();

                if (string.IsNullOrWhiteSpace(value) ||
                    value.StartsWith(';') ||
                    value.StartsWith('#'))
                {
                    continue;
                }

                if (value.StartsWith('[') && value.EndsWith(']'))
                {
                    section = value[1..^1];
                    continue;
                }

                var separator = value.IndexOf('=');

                if (separator < 0)
                    continue;

                var key = value[..separator].Trim();
                var data = value[(separator + 1)..].Trim();

                if (string.Equals(
                        section,
                        "Launcher",
                        StringComparison.OrdinalIgnoreCase))
                {
                    if (string.Equals(
                            key,
                            "ConsoleEnabled",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        consoleEnabledFound = true;

                        if (bool.TryParse(data, out var enabled))
                        {
                            ConsoleEnabled = enabled;
                        }
                        else
                        {
                            ConsoleEnabled = true;
                            configChanged = true;
                        }
                    }

                    continue;
                }

                if (string.Equals(
                        section,
                        "Warcraft",
                        StringComparison.OrdinalIgnoreCase))
                {
                    switch (key.ToLowerInvariant())
                    {
                        case "path":
                            pathFound = true;

                            WarcraftPath =
                                string.IsNullOrWhiteSpace(data)
                                    ? null
                                    : data;

                            break;

                        case "arguments":
                            argumentsFound = true;

                            WarcraftArguments =
                                string.IsNullOrWhiteSpace(data)
                                    ? null
                                    : data;

                            break;
                    }
                }
            }

            if (!consoleEnabledFound)
            {
                ConsoleEnabled = true;
                configChanged = true;
            }

            if (!pathFound)
            {
                WarcraftPath = null;
                configChanged = true;
            }

            if (!argumentsFound)
            {
                WarcraftArguments = null;
                configChanged = true;
            }

            if (configChanged)
                Save();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(
                $"Failed to load configuration: {ex}");
        }
    }

    public static void Save()
    {
        try
        {
            File.WriteAllLines(
                ConfigPath,
                [
                    "[Launcher]",
                    $"ConsoleEnabled={ConsoleEnabled}",
                    "",
                    "[Warcraft]",
                    $"Path={WarcraftPath ?? string.Empty}",
                    $"Arguments={WarcraftArguments ?? string.Empty}"
                ]);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(
                $"Failed to save configuration: {ex}");
        }
    }
}