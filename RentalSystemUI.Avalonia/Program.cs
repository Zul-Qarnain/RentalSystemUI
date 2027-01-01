using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;

namespace RentalSystemUI.Avalonia
{
    internal static class Program
    {
        // --screenshot <dir> renders key screens headlessly (no display needed).
        [STAThread]
        public static async Task Main(string[] args)
        {
            if (args.Length >= 2 && args[0] == "--screenshot")
            {
                var dir = args[1];
                Directory.CreateDirectory(dir);
                await ScreenshotRunner.CaptureAsync(dir);
                return;
            }

            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .LogToTrace();
    }
}
