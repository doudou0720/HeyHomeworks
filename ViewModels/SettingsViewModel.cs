using CommunityToolkit.Mvvm.ComponentModel;
using HeyHomeworks.Data;
using HeyHomeworks.Models;
using HeyHomeworks.Services;

namespace HeyHomeworks.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    public const string DefaultFontLabel = "默认字体";

    private readonly ISettingsRepository _repository;
    private readonly IAppearanceService _appearance;

    public SettingsViewModel(
        ISettingsRepository repository,
        IAppearanceService appearance,
        IReadOnlyList<string> fonts)
    {
        _repository = repository;
        _appearance = appearance;
        Fonts = fonts;

        var settings = repository.Load();
        // 直接赋字段，避免构造期间触发保存回调。
        _selectedFont = settings.FontFamily is not null && fonts.Contains(settings.FontFamily)
            ? settings.FontFamily
            : DefaultFontLabel;
        _fontSize = settings.FontSize;
        _opacityPercent = settings.WindowOpacity * 100;
    }

    public IReadOnlyList<string> Fonts { get; }

    public IReadOnlyList<string> Sections { get; } = ["字体", "字体大小", "窗口透明度"];

    public bool IsFontPage => SelectedIndex == 0;

    public bool IsFontSizePage => SelectedIndex == 1;

    public bool IsOpacityPage => SelectedIndex == 2;

    [ObservableProperty]
    private int _selectedIndex;

    [ObservableProperty]
    private string _selectedFont;

    [ObservableProperty]
    private double _fontSize;

    [ObservableProperty]
    private double _opacityPercent;

    partial void OnSelectedIndexChanged(int value)
    {
        OnPropertyChanged(nameof(IsFontPage));
        OnPropertyChanged(nameof(IsFontSizePage));
        OnPropertyChanged(nameof(IsOpacityPage));
    }

    partial void OnSelectedFontChanged(string value) => ApplyAndSave();

    partial void OnFontSizeChanged(double value) => ApplyAndSave();

    partial void OnOpacityPercentChanged(double value) => ApplyAndSave();

    private void ApplyAndSave()
    {
        var settings = new AppSettings
        {
            FontFamily = SelectedFont == DefaultFontLabel ? null : SelectedFont,
            FontSize = FontSize,
            WindowOpacity = OpacityPercent / 100,
        };

        _appearance.Apply(settings);
        _repository.Save(settings);
    }
}
