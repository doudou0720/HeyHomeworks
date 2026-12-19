using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace HeyHomeworks.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _greeting = "Enter a name and press Greet.";

    [RelayCommand]
    private void Greet() =>
        Greeting = string.IsNullOrWhiteSpace(Name) ? "Hello, stranger!" : $"Hello, {Name.Trim()}!";
}
