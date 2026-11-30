// Sekai.MasterMultiLiveLobby
namespace Sekai;

class MasterMultiLiveLobby
{
    public MasterMultiLiveLobby()
    {
        TailCall(System.Object..ctor);
    }

    public MultiLiveMatchingModeType ConvertMultiLiveMatchingModeTypeToMultiLiveModeType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #2
        if (ArmCondition.HS) goto B4;
        return Result();

    B4:
        _ = MasterMultiLiveLobby.MatchingLogicType;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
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

    public string ToStringForSmartBeat()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B10;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B10;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B10;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        TailCall(System.String.Concat);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public MultiLiveMatchingLogicType get_MatchingLogicType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
