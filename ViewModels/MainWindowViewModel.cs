using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HeyHomeworks.Services;

namespace HeyHomeworks.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IWindowService _windows;

    public MainWindowViewModel(IWindowService windows)
    {
        _windows = windows;
    }

    [RelayCommand]
    private void OpenSettings() => _windows.ShowSettings();
}
