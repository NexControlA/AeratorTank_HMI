using Avalonia;
using Avalonia.Controls;
using AeratorTank_PTAR.ViewModels;
using System;

namespace AeratorTank_PTAR.Views;

public partial class MainView : DrawerPage
{
    public MainView()
    {
        InitializeComponent();
    }

    protected override async void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        UpdatePage(DrawerList.SelectedIndex);
    }

    private async void DrawerList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ContentPage != null && sender is ListBox listbox)
        {
            var index = listbox.SelectedIndex;
            UpdatePage(index);
        }
    }

    private void UpdatePage(int index)
    {
        ViewModelBase page = index switch
        {
            0 => new HomeViewModel(),
            1 => new SettingsViewModel(),
            2 => new ConnectionViewModel(),
            _ => throw new NotImplementedException()
        };

        if (page != null)
            ContentPage.Content = page;

        IsOpen = false;
    }
}