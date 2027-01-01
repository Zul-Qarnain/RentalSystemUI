using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Avalonia.Views;

namespace RentalSystemUI.Avalonia
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var context = new RentalContext(AppDataServiceFactory.Create());
                desktop.MainWindow = new MainWindow(context);
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
