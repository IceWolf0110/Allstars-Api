using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Launcher.lib;

public static partial class AppConsole
{
    public static void EnableConsoleLogging(string[] args)
    {
        var consoleEnabled = args.Any(arg =>
            string.Equals(arg, "-console", StringComparison.OrdinalIgnoreCase));

        if (!consoleEnabled) return;
        _ = AllocConsole();

        Console.SetOut(new ColoredConsole(
            new StreamWriter(Console.OpenStandardOutput())
            {
                AutoFlush = true
            },
            ConsoleColor.Gray,
            "[LOG]"));

        Console.SetError(new ColoredConsole(
            new StreamWriter(Console.OpenStandardError())
            {
                AutoFlush = true
            },
            ConsoleColor.Red,
            "[ERROR]"));

        Trace.Listeners.Add(new ConsoleTraceListener());

        Console.WriteLine(
            $"Process architecture: {RuntimeInformation.ProcessArchitecture}");

        Console.WriteLine(
            $"OS architecture: {RuntimeInformation.OSArchitecture}");

        Console.WriteLine(
            $"Running under Wine: {Wine.IsWine()}");
    }
    
    [LibraryImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool AllocConsole();
}