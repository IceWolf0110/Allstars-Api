// Services/WarcraftService.cs

using System.Diagnostics;
using Launcher.lib;

namespace Launcher.Services;

internal sealed class WarcraftService
{
    private Process? _process;

    public static bool IsValidPath(string? path)
    {
        return !string.IsNullOrWhiteSpace(path)
               && File.Exists(path)
               && string.Equals(
                   Path.GetFileName(path),
                   "Warcraft III.exe",
                   StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsRunning()
    {
        try
        {
            var processes =
                Process.GetProcessesByName(
                    "Warcraft III");

            foreach (var process in processes)
            {
                try
                {
                    if (process.HasExited)
                        continue;

                    AppLogger.Debug(
                        "Warcraft III is already running " +
                        "(PID {ProcessId}).",
                        process.Id);

                    return true;
                }
                catch (InvalidOperationException)
                {
                    // Process exited while checking it.
                }
                finally
                {
                    process.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            AppLogger.Error(
                ex,
                "Failed to find Warcraft III processes.");
        }

        return false;
    }

    public async Task LaunchAsync(string path)
    {
        var workingDirectory =
            Path.GetDirectoryName(path);

        Process? process = null;

        try
        {
            process =
                Process.Start(
                    new ProcessStartInfo
                    {
                        FileName = path,

                        WorkingDirectory =
                            workingDirectory
                            ?? string.Empty,

                        Arguments =
                            AppConfig.WarcraftArguments
                            ?? string.Empty,

                        UseShellExecute = false
                    });

            if (process == null)
            {
                AppLogger.Error(
                    "Failed to start Warcraft III.");

                return;
            }

            _process = process;

            AppLogger.Info(
                "Warcraft III started with process ID {ProcessId}.",
                process.Id);

            await process.WaitForExitAsync();

            AppLogger.Info(
                "Warcraft III has exited.");
        }
        catch (Exception ex)
        {
            AppLogger.Error(
                ex,
                "Error while launching or waiting for " +
                "Warcraft III.");
        }
        finally
        {
            _process = null;
            process?.Dispose();
        }
    }

    public void Stop()
    {
        var process = _process;

        if (process == null)
            return;

        try
        {
            if (process.HasExited)
                return;

            AppLogger.Info(
                "Launcher closing; terminating Warcraft III " +
                "(PID {ProcessId}).",
                process.Id);

            process.Kill(
                entireProcessTree: true);
        }
        catch (InvalidOperationException)
        {
            // Process already exited.
        }
        catch (Exception ex)
        {
            AppLogger.Error(
                ex,
                "Failed to terminate Warcraft III " +
                "on launcher close.");
        }
    }
}