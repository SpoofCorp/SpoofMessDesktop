using CommunityToolkit.Mvvm.ComponentModel;

namespace SpoofMess.Models;

public partial class EntryModel : ObservableObject
{
    [ObservableProperty]
    private partial string Login { get; set; }

    [ObservableProperty]
    private partial string Name { get; set; }

    [ObservableProperty]
    private partial string Password { get; set; }
}
