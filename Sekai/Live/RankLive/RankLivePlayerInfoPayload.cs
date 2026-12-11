// Sekai.Live.RankLive.RankLivePlayerInfoPayload
namespace Sekai.Live.RankLive;

class RankLivePlayerInfoPayload
{
    public RankLivePlayerInfoPayload(long userId, string userName, int cardId, bool doneSpecialTraining, int consecutiveWinCount, int tier, int masterLv, int cardLv, bool isPlacement, bool shouldPlayMemorialAnimation = false)
    {
        UnresolvedCall();
        return Result();
    }

    public override string ToString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.ToDebugString<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

}
