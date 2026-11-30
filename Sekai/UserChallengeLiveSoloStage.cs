// Sekai.UserChallengeLiveSoloStage
namespace Sekai;

class UserChallengeLiveSoloStage
{
    public UserChallengeLiveSoloStage()
    {
        TailCall(System.Object..ctor);
    }

    public UserChallengeLiveSoloStage(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public ChallengeLiveStageStatus get_ChallengeLiveStageStatus()
    {
        return Result();
    }

    public ChallengeLiveStageType get_ChallengeLiveStageType()
    {
        return Result();
    }

    private void set_ChallengeLiveStageStatus(ChallengeLiveStageStatus value)
    {
        return;
    }

    private void set_ChallengeLiveStageType(ChallengeLiveStageType value)
    {
        return;
    }

}
