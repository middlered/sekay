// Sekai.UserChallengeLiveHighScoreReward
namespace Sekai;

class UserChallengeLiveHighScoreReward
{
    public UserChallengeLiveHighScoreReward()
    {
        TailCall(System.Object..ctor);
    }

    public UserChallengeLiveHighScoreReward(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public ChallengeLiveStageStatus get_ChallengeLiveHighStageStatus()
    {
        return Result();
    }

    private void set_ChallengeLiveHighStageStatus(ChallengeLiveStageStatus value)
    {
        return;
    }

}
