// Sekai.Service.MusicScoreSaveDraftDeleteService
namespace Sekai.Service;

class MusicScoreSaveDraftDeleteService
{
    public MusicScoreSaveDraftDeleteService(int slotNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<EmptyRequest>(/* … */);
        TailCall(Sekai.Service.MusicScoreSaveDraftServiceBase<__Il2CppFullySharedGenericType>..ctor);
    }

    protected override APICaller<EmptyRequest, UserCustomMusicScoreDraftListResponse> CreateApi(long userId, int slotNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Api.DeleteUserCustomMusicScoreDraftApi>(/* … */);
        return Result();
    }

}
