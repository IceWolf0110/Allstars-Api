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
                AppLogger.Info(
                    "Warcraft III path is missing or invalid. Opening picker.");

                path = await PickWarcraftAsync();

                if (path == null)
                {
                    AppLogger.Info(
                        "Warcraft III selection cancelled.");

                    return;
                }

                AppConfig.WarcraftPath = path;
                AppConfig.Save();

                AppLogger.Info(
                    "Warcraft III path saved to configuration.");
            }
            else
            {
                AppLogger.Info(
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
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            return false;

        var fileName = Path.GetFileName(path);

        return string.Equals(fileName, "Warcraft III.exe", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(fileName, "War3.exe", StringComparison.OrdinalIgnoreCase);
    }

    private async Task<string?> PickWarcraftAsync()
    {
        var files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Select Warcraft III.exe",
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new FilePickerFileType("Warcraft III executable")
                    {
                        Patterns = ["Warcraft III.exe", "War3.exe"]
                    }
                ]
            });

        if (files.Count == 0)
            return null;

        var path = files[0].TryGetLocalPath();

        if (IsValidWarcraftPath(path)) return path;

        AppLogger.Warn(
            "The selected file is not Warcraft III.exe or War3.exe.");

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