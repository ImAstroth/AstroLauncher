using Avalonia.Controls;
using Avalonia.Interactivity;
using AstroLauncher.ViewModels.Dialogs;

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
    
    private void OnMinimizeButtonClicked(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void OnCloseButtonClicked(object sender, RoutedEventArgs e)
    {
        Close();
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
        if (DataContext is CreateInstallationViewModel { CanCreate: true } vm)
            Close(vm.ToResult());
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(null);
}