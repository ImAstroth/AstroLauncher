using System.Collections.ObjectModel;
using System.Threading.Tasks;
using AstroLauncher.Classes;
using AstroLauncher.JSON;
using CommunityToolkit.Mvvm.ComponentModel;
using AstroLauncher.Utils.MinecraftControls;

namespace AstroLauncher.ViewModels.Dialogs;

public partial class CreateInstallationViewModel : ViewModelBase
{
    private readonly MinecraftActions _minecraftActions = new();
    
    public ObservableCollection<string> Versions { get; } = new();
    
    [ObservableProperty, NotifyPropertyChangedFor(nameof(CanCreate))]
    private string _name = "";

    [ObservableProperty, NotifyPropertyChangedFor(nameof(CanCreate))]
    private string? _selectedVersion;

    [ObservableProperty]
    private string _javaArguments = "";

    public CreateInstallationViewModel()
    {
        _ = LoadVersionsIntoCollectionAsync();
    }
    
    private async Task LoadVersionsIntoCollectionAsync()
    {
        var loadedVersions = await _minecraftActions.LoadVersionsAsync();

        Versions.Clear();
        foreach (var version in loadedVersions)
        {
            Versions.Add(version);
        }
    }
    
    public bool CanCreate =>
        !string.IsNullOrWhiteSpace(Name) && SelectedVersion is not null;
    
    public Instance BuildInstance() => new()
    {
        Name = Name.Trim(),
        MinecraftVersion = SelectedVersion!,
        JavaArguments = JavaArguments
    };

    public NewInstallation ToResult() =>
        new(Name.Trim(), SelectedVersion!, JavaArguments.Trim());
}