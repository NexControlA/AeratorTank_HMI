using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AeratorTank_PTAR.ViewModels;

public partial class ConnectionViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial ObservableCollection<int> BaudRate { get; set; } =
    [
        9600,
        19200,
        38400,
        115200
    ];

    [ObservableProperty] public partial ObservableCollection<int> DataLength { get; set; } = [7, 8];

    [ObservableProperty] public partial ObservableCollection<string> Parity { get; set; } = ["None", "Even", "Odd"];

    [ObservableProperty] public partial ObservableCollection<int> StopBits { get; set; } = [1, 2];
}