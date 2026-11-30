using CommunityToolkit.Mvvm.ComponentModel;
using SpoofMess.Bases;
using SpoofMess.Models;
using System.Collections.ObjectModel;

namespace SpoofMess.ViewModels.FileViewModels;

public abstract partial class ObjectViewModel : ObservableObject
{
    public ObservableCollection<FileObject> Files { get; set; } = [];
    public ObservableCollection<IScrollableAttachment> ScrollableFiles => [.. Files.OfType<IScrollableAttachment>()];

    public int CurrentIndex { get; set; } = 0;
    public abstract string Icon { get; init; }

    public abstract ObjectViewModel Clone();

    public virtual void Add(FileObject fileObject) =>
        Files.Add(fileObject);

    public bool CanScroll(int value) =>
        ScrollableFiles.Count > 0 && ScrollableFiles.Count > value && value >= 0;
}
