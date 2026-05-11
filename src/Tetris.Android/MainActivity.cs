using Android.App;
using Android.Content.PM;
using Avalonia.Android;

namespace Tetris.AndroidApp;

[Activity(
    Label = "Tetris",
    Theme = "@style/TetrisTheme",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public sealed class MainActivity : AvaloniaMainActivity
{
}
