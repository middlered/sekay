// Sekai.MasterEvent
namespace Sekai;

class MasterEvent
{
    public MasterEvent()
    {
        TailCall(System.Object..ctor);
    }

    public bool HasVirtualLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, #0
        return Result();

    B6:
        return Result();
    }

    public bool IsPlayableEvent()
    {
        TailCall(Sekai.EventUtility.IsPlayableEvent);
    }

    public bool IsWorldBloomEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.op_Equality(/* … */);
        return Result();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public UnitType get_BonusUnitType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
