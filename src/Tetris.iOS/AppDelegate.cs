using Avalonia;
using Avalonia.iOS;
using Foundation;
using Tetris.UI;

namespace Tetris.iOSApp;

[Register("AppDelegate")]
public sealed class AppDelegate : AvaloniaAppDelegate<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        return base.CustomizeAppBuilder(builder)
            .WithInterFont();
    }
}
