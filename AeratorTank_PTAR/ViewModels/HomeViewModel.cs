using CommunityToolkit.Mvvm.ComponentModel;

namespace AeratorTank_PTAR.ViewModels;

public partial class HomeViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}