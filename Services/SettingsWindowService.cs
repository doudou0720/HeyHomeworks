using Avalonia.Controls;
using Avalonia.Media;
using HeyHomeworks.Data;
using HeyHomeworks.ViewModels;
using HeyHomeworks.Views;

namespace HeyHomeworks.Services;

public sealed class SettingsWindowService : IWindowService
{
    private readonly Window _owner;
    private readonly ISettingsRepository _repository;
    private readonly IAppearanceService _appearance;
    private SettingsWindow? _window;

    public SettingsWindowService(Window owner, ISettingsRepository repository, IAppearanceService appearance)
    {
        _owner = owner;
        _repository = repository;
        _appearance = appearance;
    }

    public void ShowSettings()
    {
        if (_window is null)
        {
            var fonts = new List<string> { SettingsViewModel.DefaultFontLabel };
            fonts.AddRange(FontManager.Current.SystemFonts
                .Select(font => font.Name)
                .Distinct()
                .OrderBy(name => name, StringComparer.CurrentCultureIgnoreCase));

            _window = new SettingsWindow
            {
                DataContext = new SettingsViewModel(_repository, _appearance, fonts)
            };
            _window.Closed += (_, _) => _window = null;
        }

        _window.Show(_owner);
    }
}
