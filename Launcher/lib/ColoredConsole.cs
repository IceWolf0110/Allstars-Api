using System.Text;

namespace Launcher.lib;

public sealed class ColoredConsole(
    TextWriter writer,
    ConsoleColor color,
    string prefix) : TextWriter
{
    public override Encoding Encoding => writer.Encoding;

    public override void Write(char value)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;

        try
        {
            writer.Write(value);
        }
        finally
        {
            Console.ForegroundColor = previous;
        }
    }

    public override void Write(string? value)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;

        try
        {
            writer.Write(value);
        }
        finally
        {
            Console.ForegroundColor = previous;
        }
    }

    public override void WriteLine()
    {
        WriteLine(string.Empty);
    }

    public override void WriteLine(string? value)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;

        try
        {
            writer.WriteLine($"{prefix} {value}");
        }
        finally
        {
            Console.ForegroundColor = previous;
        }
    }
}