using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HeyHomeworks.Data;
using HeyHomeworks.Services;
using HeyHomeworks.ViewModels;
using HeyHomeworks.Views;

namespace HeyHomeworks;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var settingsRepository = new JsonSettingsRepository();
            var appearance = new AvaloniaAppearanceService();
            appearance.Apply(settingsRepository.Load());

            var mainWindow = new MainWindow();
            var windows = new SettingsWindowService(mainWindow, settingsRepository, appearance);
            mainWindow.DataContext = new MainWindowViewModel(windows);
            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
