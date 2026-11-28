using AstroLauncher.JSON;
using AstroLauncher.ViewModels;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AstroLauncher.Views.Dialogs;
using Avalonia.Interactivity;

namespace AstroLauncher.Views;

public partial class InstancesView : UserControl
{
    public InstancesView()
    {
        InitializeComponent();
    }
    
    private async void NewInstallation_Click(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner)
            return;

        var dialog = new CreateInstallationWindow();
        var result = await dialog.ShowDialog<NewInstallation?>(owner);

        if (result is not null && DataContext is InstancesViewModel vm)
            vm.AddInstallation(result);
    }
}