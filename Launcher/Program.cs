using Avalonia;
using Avalonia.Controls;
using Launcher.lib;

namespace Launcher;

internal static class Program
{
    public static void Main(string[] args)
    {
        AppConfig.Load();

        AppLogger.Initialize(AppConfig.ConsoleEnabled);

        AppLogger.Info("Starting launcher.");

        var builder = AppBuilder
            .Configure<Application>()
            .UsePlatformDetect()
            .LogToTrace();

        builder = Wine.ConfigureCompositionModeForWine(builder);

        builder.Start(AppMain, args);
    }

    private static void AppMain(Application app, string[] args)
    {
        var window = new MainWindow();

        window.Show();

        app.Run(window);
    }
}