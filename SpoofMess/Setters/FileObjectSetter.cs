using CommonObjects.DTO;
using SpoofMess.Models;

namespace SpoofMess.Setters;

public static class FileObjectSetter
{
    extension(FileMetadata fileMetadata)
    {
        public FileObject Set() =>
        new()
        {
            Token = fileMetadata.Token,
            Id = fileMetadata.Id,
            Name = fileMetadata.OriginalName,
            Size = fileMetadata.Size
        };
    }
}