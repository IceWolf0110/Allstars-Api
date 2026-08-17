using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using ZLogger;

namespace Launcher.lib;

public static partial class AppLogger
{
    private static ILogger? _logger;
    private static ILoggerFactory? _factory;

    public static void Initialize(bool consoleEnabled)
    {
        if (_logger != null)
            return;

        if (consoleEnabled)
            EnableConsole();

        _factory = LoggerFactory.Create(logging =>
        {
            logging.SetMinimumLevel(LogLevel.Debug);

            logging.AddZLoggerConsole(options =>
            {
                options.UsePlainTextFormatter(formatter =>
                {
                    formatter.SetPrefixFormatter(
                        $"[{0:short}] ",
                        (in template, in info) =>
                            template.Format(info.LogLevel));
                });
            });
        });

        _logger = _factory.CreateLogger("Launcher");

        Info(
            "Process architecture: {Architecture}",
            RuntimeInformation.ProcessArchitecture);

        Info(
            "OS architecture: {Architecture}",
            RuntimeInformation.OSArchitecture);

        Info(
            "Running under Wine: {IsWine}",
            Wine.IsWine());
    }

    private static void EnableConsole()
    {
        if (OperatingSystem.IsWindows())
            _ = AllocConsole();

        Trace.Listeners.Add(new ConsoleTraceListener());
    }

    #pragma warning disable CA1873
    #pragma warning disable CA2254

    public static void Info(string message)
        => _logger?.LogInformation("{Message}", message);

    public static void Info(string template, params object?[] args)
        => _logger?.LogInformation(template, args);

    public static void Debug(string message)
        => _logger?.LogDebug("{Message}", message);

    public static void Debug(string template, params object?[] args)
        => _logger?.LogDebug(template, args);

    public static void Warn(string message)
        => _logger?.LogWarning("{Message}", message);
    
    public static void Warn(string template, params object?[] args)
        => _logger?.LogDebug(template, args);

    public static void Error(string message)
        => _logger?.LogError("{Message}", message);

    public static void Error(
        Exception exception,
        string message)
        => _logger?.LogError(exception, "{Message}", message);
    
    #pragma warning restore CA1873
    #pragma warning restore CA2254
    
    [LibraryImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool AllocConsole();
}