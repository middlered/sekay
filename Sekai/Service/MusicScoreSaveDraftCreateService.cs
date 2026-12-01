// Sekai.Service.MusicScoreSaveDraftCreateService
namespace Sekai.Service;

class MusicScoreSaveDraftCreateService
{
    public MusicScoreSaveDraftCreateService(int slotNo, UserCustomMusicScoreDraftCreateRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Service.MusicScoreSaveDraftServiceBase<__Il2CppFullySharedGenericType>..ctor);
    }

    protected override APICaller<UserCustomMusicScoreDraftCreateRequest, UserCustomMusicScoreDraftListResponse> CreateApi(long userId, int slotNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Api.PostUserCustomMusicScoreDraftApi>(/* … */);
        return Result();
    }

}
