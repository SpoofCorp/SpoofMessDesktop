using AdditionalHelpers.Services;
using CommonObjects.DTO;
using CommonObjects.Requests.Stickers;
using CommonObjects.Results;
using SpoofMess.Services.Api;
using System.Net.Http;

namespace SpoofMess.ServiceRealizations.Api;

internal class StickerPackApiService(
    HttpClient client,
    ISerializer serializer) : ApiService(
        client,
        serializer), IStickerPackApiService
{
    public async Task<Result<StickerPackDTO>> Create(CreateStickerPackRequest request, CancellationToken token = default) =>
        await PostAsync<CreateStickerPackRequest, StickerPackDTO>("api/StickerPack/Create", request, token);

    public async Task<Result<StickerPackDTO>> Get(GetStickerPackRequest request, CancellationToken token = default) =>
        await PostAsync<GetStickerPackRequest, StickerPackDTO>("api/StickerPack/Get", request, token);
}