using AstroLauncher.Classes;
using AstroLauncher.JSON;
using AstroLauncher.ViewModels;
using AstroLauncher.ViewModels.Dialogs;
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
        if (TopLevel.GetTopLevel(this) is not Window owner) return;

        var dialog = new CreateInstallationWindow
        {
            DataContext = new CreateInstallationViewModel()
        };

        var result = await dialog.ShowDialog<Instance?>(owner);

        if (result is not null && DataContext is InstancesViewModel vm)
            vm.Instances.Add(result);
    }
}