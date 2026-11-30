using CommonObjects.DTO;
using SpoofMess.Models.API;

namespace SpoofMess.Setters;

public static class StickerPackSetter
{
    extension(StickerPackDTO stickerPack)
    {
        public StickerPack Set() =>
        new()
        {
            Author = stickerPack.Author,
            Preview = stickerPack.FileMetadata.Set(),
            Key = stickerPack.Key,
            Stickers = [.. stickerPack.Stickers ?? []],
            Title = stickerPack.Title
        };
    }
}