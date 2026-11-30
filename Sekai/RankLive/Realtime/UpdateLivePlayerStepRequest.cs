// Sekai.RankLive.Realtime.UpdateLivePlayerStepRequest
namespace Sekai.RankLive.Realtime;

class UpdateLivePlayerStepRequest
{
    public UpdateLivePlayerStepRequest(PlayerStep newPlayerStep)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        System.Int64.ToString(/* … */);
        CallConstructor<RankLive.Realtime.Request<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

}
