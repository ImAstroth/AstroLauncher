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

    private void Create_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is CreateInstallationViewModel { CanCreate: true } vm)
            Close(vm.ToResult());
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(null);
}