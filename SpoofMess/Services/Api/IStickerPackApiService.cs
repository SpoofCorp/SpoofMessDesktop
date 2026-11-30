using CommonObjects.DTO;
using CommonObjects.Requests.Stickers;
using CommonObjects.Results;

namespace SpoofMess.Services.Api;

public interface IStickerPackApiService
{
    public Task<Result<StickerPackDTO>> Get(GetStickerPackRequest request, CancellationToken token = default);
    public Task<Result<StickerPackDTO>> Create(CreateStickerPackRequest request, CancellationToken token = default);
}
