using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AstroLauncher.ViewModels.Dialogs;
using Avalonia.Input;

namespace AstroLauncher.Views.Dialogs;

public partial class CreateInstallationWindow : Window
{
    public CreateInstallationWindow()
    {
        InitializeComponent();
        DataContext = new CreateInstallationViewModel();
    }
    
    private void SetupDrag(object? sender, PointerPressedEventArgs e)
    {
        BeginMoveDrag(e);
    }

    public void OnResizePressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border { Tag: not null } border)
        {
            if (Enum.TryParse<WindowEdge>(border.Tag.ToString(), out var edge))
            {
                BeginResizeDrag(edge, e);
            }
        }
    }

    private void Create_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is CreateInstallationViewModel vm && vm.CanCreate)
            Close(vm.BuildInstance());
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(null);
}