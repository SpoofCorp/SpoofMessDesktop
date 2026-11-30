using CommonObjects.Requests.Files;
using CommonObjects.Results;
using CommunityToolkit.Mvvm.Input;
using SpoofMess.Models;
using SpoofMess.ServiceRealizations;
using SpoofMess.ServiceRealizations.Api;
using SpoofMess.Services;
using SpoofMess.Services.Api;

namespace SpoofMess.ViewModels.Settings;

public partial class StickerPackViewModel(
    UserInfo userInfo,
    IFileService fileService, 
    IFileApiService fileApiService,
    IFingerprintService fingerprintService,
    IStickerPackApiService stickerPackApiService,
    IAppLifeCycleService appLifeCycleService) : AdditionalViewModel(appLifeCycleService)
{
    private readonly IStickerPackApiService _stickerPackApiService = stickerPackApiService;

    public UserInfo UserInfo { get; } = userInfo;
    protected override Task InitializeAsync(bool initialize)
    {
        return base.InitializeAsync(initialize);
    }

    [RelayCommand]
    public async Task Create()
    {
        var result = await _stickerPackApiService.Get(new("first_sticker", true));
    }

    public override async void OnClose()
    {
        base.OnClose();
    }
}
