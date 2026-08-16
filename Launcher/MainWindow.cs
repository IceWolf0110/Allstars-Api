using Avalonia.Controls;
using Avalonia.Platform.Storage;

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
            var files = await StorageProvider.OpenFilePickerAsync(
                new FilePickerOpenOptions
                {
                    Title = "Select Warcraft III.exe",
                    AllowMultiple = false,
                    FileTypeFilter =
                    [
                        new FilePickerFileType("Warcraft III executable")
                        {
                            Patterns = ["Warcraft III.exe"]
                        }
                    ]
                });

            if (files.Count == 0)
                return;

            var path = files[0].TryGetLocalPath();

            if (path == null ||
                !string.Equals(
                    Path.GetFileName(path),
                    "Warcraft III.exe",
                    StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            await System.Console.Out.WriteLineAsync(
                $"Warcraft III path: {path}");
        }
        catch (Exception ex)
        {
            await System.Console.Error.WriteLineAsync(
                $"Failed to select Warcraft III.exe: {ex}");
        }
    }
}