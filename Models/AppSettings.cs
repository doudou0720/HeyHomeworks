namespace HeyHomeworks.Models;

public sealed class AppSettings
{
    public const double MinFontSize = 12;
    public const double MaxFontSize = 28;
    public const double MinWindowOpacity = 0.3;
    public const double MaxWindowOpacity = 1.0;
    public const double DefaultFontSize = 14;
    public const double DefaultWindowOpacity = 0.7;

    public string? FontFamily { get; set; }

    public double FontSize { get; set; } = DefaultFontSize;

    public double WindowOpacity { get; set; } = DefaultWindowOpacity;

    public void Clamp()
    {
        FontFamily = string.IsNullOrWhiteSpace(FontFamily) ? null : FontFamily;
        FontSize = double.IsFinite(FontSize)
            ? Math.Clamp(FontSize, MinFontSize, MaxFontSize)
            : DefaultFontSize;
        WindowOpacity = double.IsFinite(WindowOpacity)
            ? Math.Clamp(WindowOpacity, MinWindowOpacity, MaxWindowOpacity)
            : DefaultWindowOpacity;
    }
}
