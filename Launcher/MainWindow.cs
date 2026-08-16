using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Launcher.lib;

namespace Launcher;

internal sealed class MainWindow : Window
{
    public MainWindow()
    {
        ShowInTaskbar = false;
        WindowDecorations = WindowDecorations.None;
        Width = 1;
        Height = 1;
        Opacity = 0;

        _ = OpenWarcraftAsync();
    }

    private async Task OpenWarcraftAsync()
    {
        try
        {
            var path = AppConfig.WarcraftPath;

            if (!IsValidWarcraftPath(path))
            {
                AppLogger.Warn(
                    "Warcraft III path is missing or invalid. Opening picker.");

                path = await PickWarcraftAsync();

                if (path == null)
                {
                    AppLogger.Warn(
                        "Warcraft III selection cancelled.");

                    return;
                }

                AppConfig.WarcraftPath = path;
                AppConfig.Save();

                AppLogger.Debug(
                    "Warcraft III path saved to configuration.");
            }
            else
            {
                AppLogger.Debug(
                    "Using Warcraft III path from configuration: {Path}",
                    path);
            }

            if (path == null)
            {
                AppLogger.Error(
                    "Warcraft III path is null.");

                return;
            }

            await LaunchWarcraft(path);
        }
        catch (Exception ex)
        {
            AppLogger.Error(
                ex,
                "Failed to launch Warcraft III.");
        }
    }

    private static bool IsValidWarcraftPath(string? path)
    {
        return !string.IsNullOrWhiteSpace(path) &&
               File.Exists(path) &&
               string.Equals(
                   Path.GetFileName(path),
                   "Warcraft III.exe",
                   StringComparison.OrdinalIgnoreCase);
    }

    private async Task<string?> PickWarcraftAsync()
    {
        var files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Select Warcraft III executable",
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new FilePickerFileType("Warcraft III executable")
                    {
                        Patterns = ["Warcraft III.exe", "war3.exe", "Frozen Throne.exe"]
                    }
                ]
            });

        if (files.Count == 0)
            return null;

        var path = files[0].TryGetLocalPath();

        if (IsValidWarcraftPath(path)) return path;
        
        AppLogger.Warn(
            "The selected file is not Warcraft III.exe.");

        return null;

    }

    private async Task LaunchWarcraft(string path)
    {
        var workingDirectory =
            Path.GetDirectoryName(path);

        var process = Process.Start(
            new ProcessStartInfo
            {
                FileName = path,
                WorkingDirectory = workingDirectory ?? string.Empty,
                Arguments = AppConfig.WarcraftArguments ?? string.Empty,
                UseShellExecute = false
            });

        if (process == null)
        {
            AppLogger.Error(
                "Failed to start Warcraft III.");

            return;
        }

        AppLogger.Info(
            "Warcraft III started with process ID {ProcessId}.",
            process.Id);

        await process.WaitForExitAsync();

        AppLogger.Info(
            "Warcraft III has exited. Press any key to exit.");
        
        Console.ReadKey();

        Close();
    }
}