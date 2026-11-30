// Sekai.UserVirtualLiveRankingResult
namespace Sekai;

class UserVirtualLiveRankingResult
{
    public UserVirtualLiveRankingResult()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public RankingStatus get_RankingStatus()
    {
        return Result();
    }

    private void set_RankingStatus(RankingStatus value)
    {
        return;
    }

}
