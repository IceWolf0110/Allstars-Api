using System.Runtime.InteropServices;
using Avalonia;

namespace Launcher.lib;

public static class Wine
{
    public static bool IsWine()
    {
        if (!OperatingSystem.IsWindows())
            return false;

        if (!NativeLibrary.TryLoad("ntdll.dll", out var ntdll))
            return false;

        try
        {
            return NativeLibrary.TryGetExport(
                ntdll,
                "wine_get_version",
                out _);
        }
        finally
        {
            NativeLibrary.Free(ntdll);
        }
    }

    public static AppBuilder ConfigureCompositionModeForWine(
        AppBuilder builder)
    {
        if (!IsWine())
            return builder;

        return builder.With(new Win32PlatformOptions
        {
            CompositionMode =
            [
                Win32CompositionMode.RedirectionSurface
            ]
        });
    }
}