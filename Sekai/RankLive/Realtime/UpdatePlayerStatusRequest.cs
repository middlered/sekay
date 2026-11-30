// Sekai.RankLive.Realtime.UpdatePlayerStatusRequest
namespace Sekai.RankLive.Realtime;

class UpdatePlayerStatusRequest
{
    public UpdatePlayerStatusRequest(PlayerStep newPlayerStep, string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<RankLive.Realtime.Request<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();
    }

    public override void Cancel()
    {
        return;
    }

}
