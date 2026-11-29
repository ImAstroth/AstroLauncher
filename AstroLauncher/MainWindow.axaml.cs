using System;
using System.Diagnostics;
using AstroLauncher.Utils.MinecraftControls;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AstroLauncher.Launcher;
using AstroLauncher.ViewModels;

namespace AstroLauncher;

public partial class MainWindow : Window
{
    
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
        ExtendClientAreaToDecorationsHint = true;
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
    
    // public async void OnLaunchButtonClicked(object sender, RoutedEventArgs e)
    // {
    //     await _minecraftActions.LaunchMinecraftAsync(VersionsMenu, UsernameBox);
    // }
    //
    //
    // public void OnLoginClicked(object sender, RoutedEventArgs e)
    // {
    //     var input = UsernameBox.Text;
    //
    //     if (string.IsNullOrWhiteSpace(input))
    //     {
    //         return;
    //     }
    //
    //     var account = new LauncherAccount 
    //     { 
    //         Username = input,
    //         IsMicrosoft = false
    //     };
    //
    //     Managers.AccountManager.Save(account);
    //     
    //     Debug.WriteLine($"Saved: {account.DisplayName}");
    // }

    private void SetupDrag(object? sender, PointerPressedEventArgs e)
    {
        BeginMoveDrag(e);
    }

}