using SpoofMess.Enums;
using SpoofMess.Models;
using System.Windows;
using System.Windows.Controls;

namespace SpoofMess.ViewElements;

public class AttachmentViewSelector : DataTemplateSelector
{
    public DataTemplate FileTemplate { get; set; } = null!;
    public DataTemplate AudioTemplate { get; set; } = null!;
    public DataTemplate VideoTemplate { get; set; } = null!;
    public DataTemplate AudioMessageTemplate { get; set; } = null!;
    public DataTemplate VideoMessageTemplate { get; set; } = null!;
    public DataTemplate ImageTemplate { get; set; } = null!;

    public override DataTemplate SelectTemplate(object item, DependencyObject container)
    {
        if(item is FileObject fileObject)
        {
            return fileObject.Category switch
            {
                FileCategory.Video => VideoTemplate,
                FileCategory.Image => ImageTemplate,
                FileCategory.File => FileTemplate,
                FileCategory.Audio => AudioTemplate,
                FileCategory.VoiceMessage => AudioMessageTemplate,
                FileCategory.VideoMessage => VideoMessageTemplate,
                _ => FileTemplate
            };
        }
        return base.SelectTemplate(item, container);
    }
}