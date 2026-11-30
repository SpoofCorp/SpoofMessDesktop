using CommonObjects.DTO;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace SpoofMess.Models.API;

public partial class StickerPack : ObservableObject
{
    [ObservableProperty]
    public partial FileObject Preview { get; set; }
    [ObservableProperty]
    public partial string Key { get; set; }
    [ObservableProperty]
    public partial string? Title { get; set; }
    [ObservableProperty]
    public partial string Author { get; set; }
    [ObservableProperty]
    public partial ObservableCollection<StickerDTO> Stickers { get; set; }
}
