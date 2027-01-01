using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Avalonia.Views;
using RentalSystemUI.Models;

namespace RentalSystemUI.Avalonia
{
    /// <summary>
    /// Headless screenshot mode: renders key screens to PNGs without a display.
    /// Usage: RentalSystemUI.Avalonia --screenshot &lt;output-dir&gt;
    /// </summary>
    public static class ScreenshotRunner
    {
        public static async Task CaptureAsync(string outputDir)
        {
            Console.WriteLine("screenshot: configuring headless Avalonia...");
            AppBuilder.Configure<App>()
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
            Console.WriteLine("screenshot: headless platform ready");

            var data = new DemoDataService();
            var ctx = new RentalContext(data);
            Console.WriteLine("screenshot: creating main window...");
            var window = new MainWindow(ctx);
            Console.WriteLine("screenshot: showing window...");
            window.Show();
            Pump();
            Console.WriteLine("screenshot: window shown");

            // 1. Login screen (not signed in)
            Capture(window, outputDir, "01-login.png");

            // 2. Tenant screens
            LoginAs(ctx, "tenant@demo");
            window.ShowView("Dashboard");
            Capture(window, outputDir, "02-tenant-dashboard.png");
            window.ShowView("Search");
            Capture(window, outputDir, "03-tenant-search.png");
            window.ShowView("PropertyDetails", 2);
            Capture(window, outputDir, "04-tenant-property-details.png");
            window.ShowView("Messages");
            Capture(window, outputDir, "05-tenant-messages.png");
            window.ShowView("Payments");
            Capture(window, outputDir, "06-tenant-payments.png");

            // 3. Landlord screens
            LoginAs(ctx, "landlord@demo");
            window.ShowView("Dashboard");
            Capture(window, outputDir, "07-landlord-dashboard.png");
            window.ShowView("Requests");
            Capture(window, outputDir, "08-landlord-requests.png");

            // 4. Admin screen
            LoginAs(ctx, "admin@demo");
            window.ShowView("AdminOverview");
            Capture(window, outputDir, "09-admin-overview.png");

            Console.WriteLine($"Screenshots written to {outputDir}");
        }

        private static void LoginAs(RentalContext ctx, string email)
        {
            ctx.CurrentUser = ctx.Data.Login(email, "demo");
            ctx.Shell?.RefreshChrome();
        }

        private static void Capture(MainWindow window, string outputDir, string fileName)
        {
            Pump();
            Pump();
            var bitmap = window.CaptureRenderedFrame();
            var path = Path.Combine(outputDir, fileName);
            bitmap.Save(path);
            bitmap.Dispose();
            Console.WriteLine($"  saved {fileName}");
        }

        private static void Pump()
        {
            // Let layout and render passes run in the headless dispatcher.
            Dispatcher.UIThread.RunJobs();
        }
    }
}
