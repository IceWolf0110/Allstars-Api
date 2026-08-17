using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Launcher.Dialogs;
using Launcher.Services;
using Launcher.lib;

namespace Launcher;

internal sealed class MainWindow : Window
{
    private readonly WarcraftService _warcraft;

    private bool _started;

    public MainWindow()
    {
        _warcraft = new WarcraftService();

        ShowInTaskbar = false;
        WindowDecorations = WindowDecorations.None;

        Width = 1;
        Height = 1;
        Opacity = 0;
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        if (_started)
            return;

        _started = true;

        _ = StartAsync();
    }

    protected override void OnClosing(
        WindowClosingEventArgs e)
    {
        base.OnClosing(e);

        _warcraft.Stop();
    }

    private async Task StartAsync()
    {
        await Task.Yield();

        try
        {
            var path = AppConfig.WarcraftPath;

            if (!WarcraftService.IsValidPath(path))
            {
                AppLogger.Warn(
                    "Warcraft III path is missing or invalid. " +
                    "Opening picker.");

                path = await PickWarcraftAsync();

                if (path == null)
                {
                    AppLogger.Warn(
                        "Warcraft III selection cancelled.");

                    ShutdownLauncher();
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

            // Explicit null check so the compiler knows
            // path is definitely non-null.
            if (path == null)
            {
                AppLogger.Error(
                    "Warcraft III path is null.");

                ShutdownLauncher();
                return;
            }

            await LaunchLoopAsync(path);
        }
        catch (Exception ex)
        {
            AppLogger.Error(
                ex,
                "Failed to launch Warcraft III.");

            ShutdownLauncher();
        }
    }

    private async Task LaunchLoopAsync(string path)
    {
        while (true)
        {
            var isRunning = await Task.Run(
                WarcraftService.IsRunning);
            
            if (isRunning)
            {
                AppLogger.Warn(
                    "Warcraft III is already running.");

                var result =
                    await WarcraftRunningDialog.ShowAsync();

                if (result == WarcraftDialogResult.Close)
                {
                    AppLogger.Info(
                        "User selected Close.");

                    ShutdownLauncher();
                    return;
                }

                AppLogger.Info(
                    "User selected Try Again.");

                await Task.Delay(50);

                continue;
            }

            await _warcraft.LaunchAsync(path);

            ShutdownLauncher();
            return;
        }
    }

    private async Task<string?> PickWarcraftAsync()
    {
        var files =
            await StorageProvider.OpenFilePickerAsync(
                new FilePickerOpenOptions
                {
                    Title =
                        "Select Warcraft III executable",

                    AllowMultiple = false,

                    FileTypeFilter =
                    [
                        new FilePickerFileType(
                            "Warcraft III executable")
                        {
                            Patterns =
                            [
                                "Warcraft III.exe",
                                "war3.exe",
                                "Frozen Throne.exe"
                            ]
                        }
                    ]
                });

        if (files.Count == 0)
            return null;

        var path =
            files[0].TryGetLocalPath();

        if (WarcraftService.IsValidPath(path))
            return path;

        AppLogger.Warn(
            "The selected file is not Warcraft III.exe.");

        return null;
    }

    private static void ShutdownLauncher()
    {
        AppLogger.Debug(
            "Shutting down launcher.");

        if (Application.Current?.ApplicationLifetime
            is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
            return;
        }

        Environment.Exit(0);
    }
}