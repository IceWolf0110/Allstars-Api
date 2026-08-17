using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Launcher.Dialogs;

internal sealed class WarcraftRunningDialog : Window
{
    private readonly TaskCompletionSource<WarcraftDialogResult>
        _result =
            new(
                TaskCreationOptions
                    .RunContinuationsAsynchronously);

    private WarcraftRunningDialog()
    {
        Title = "Warcraft III is already running";

        Width = 440;
        Height = 210;

        MinWidth = 440;
        MinHeight = 210;

        MaxWidth = 440;
        MaxHeight = 210;

        CanResize = false;

        ShowInTaskbar = false;

        WindowStartupLocation =
            WindowStartupLocation.CenterScreen;

        WindowDecorations =
            WindowDecorations.Full;

        var message = new TextBlock
        {
            Text =
                "An instance of Warcraft III is already running.\n" +
                "Close the existing game and try again.",

            FontSize = 14,

            TextWrapping =
                TextWrapping.Wrap,

            HorizontalAlignment =
                HorizontalAlignment.Center,

            TextAlignment =
                TextAlignment.Center
        };

        var closeButton = new Button
        {
            Content = "Close",

            Width = 120,
            Height = 36,

            HorizontalContentAlignment =
                HorizontalAlignment.Center,

            VerticalContentAlignment =
                VerticalAlignment.Center
        };

        var tryAgainButton = new Button
        {
            Content = "Try Again",

            Width = 120,
            Height = 36,

            HorizontalContentAlignment =
                HorizontalAlignment.Center,

            VerticalContentAlignment =
                VerticalAlignment.Center
        };

        closeButton.Click += (_, _) =>
        {
            Complete(
                WarcraftDialogResult.Close);
        };

        tryAgainButton.Click += (_, _) =>
        {
            Complete(
                WarcraftDialogResult.TryAgain);
        };

        var buttons = new StackPanel
        {
            Orientation =
                Orientation.Horizontal,

            HorizontalAlignment =
                HorizontalAlignment.Center,

            Spacing = 10,

            Children =
            {
                closeButton,
                tryAgainButton
            }
        };

        Content = new StackPanel
        {
            Margin =
                new Thickness(28),

            Spacing = 24,

            HorizontalAlignment =
                HorizontalAlignment.Stretch,

            VerticalAlignment =
                VerticalAlignment.Center,

            Children =
            {
                message,
                buttons
            }
        };

        Closed += (_, _) =>
        {
            _result.TrySetResult(
                WarcraftDialogResult.Close);
        };
    }

    public static async Task<WarcraftDialogResult> ShowAsync()
    {
        var dialog =
            new WarcraftRunningDialog();

        dialog.Show();

        return await dialog._result.Task;
    }

    private void Complete(
        WarcraftDialogResult result)
    {
        _result.TrySetResult(result);

        Close();
    }
}

internal enum WarcraftDialogResult
{
    Close,
    TryAgain
}