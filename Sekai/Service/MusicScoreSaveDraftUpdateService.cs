// Sekai.Service.MusicScoreSaveDraftUpdateService
namespace Sekai.Service;

class MusicScoreSaveDraftUpdateService
{
    public MusicScoreSaveDraftUpdateService(int slotNo, UserCustomMusicScoreDraftUpdateRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Service.MusicScoreSaveDraftServiceBase<__Il2CppFullySharedGenericType>..ctor);
    }

    protected override APICaller<UserCustomMusicScoreDraftUpdateRequest, UserCustomMusicScoreDraftListResponse> CreateApi(long userId, int slotNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Api.PatchUserCustomMusicScoreDraftScoreUpdateApi>(/* … */);
        return Result();
    }

}
