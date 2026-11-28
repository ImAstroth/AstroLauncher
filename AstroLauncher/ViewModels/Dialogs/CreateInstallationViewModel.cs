using System.Collections.ObjectModel;
using AstroLauncher.JSON;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AstroLauncher.ViewModels.Dialogs;

public partial class CreateInstallationViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanCreate))]
    private string _name = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanCreate))]
    private string? _selectedVersion;

    [ObservableProperty]
    private string _javaArguments = "";

    public ObservableCollection<string> Versions { get; } = new()
    {
        "1.21.4", "1.20.1", "1.19.4" // TODO: load real list here
    };

    public bool CanCreate =>
        !string.IsNullOrWhiteSpace(Name) && SelectedVersion is not null;

    public NewInstallation ToResult() =>
        new(Name.Trim(), SelectedVersion!, JavaArguments.Trim());
}