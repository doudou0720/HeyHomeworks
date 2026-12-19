using Avalonia;
using Avalonia.Media;
using HeyHomeworks.Models;

namespace HeyHomeworks.Services;

public sealed class AvaloniaAppearanceService : IAppearanceService
{
    public void Apply(AppSettings settings)
    {
        var resources = Application.Current!.Resources;
        resources["AppFontFamily"] = settings.FontFamily is null
            ? FontFamily.Default
            : new FontFamily(settings.FontFamily);
        resources["AppFontSize"] = settings.FontSize;
        resources["AppTitleFontSize"] = settings.FontSize * 1.7;
        resources["AppWindowOpacity"] = settings.WindowOpacity;
    }
}
