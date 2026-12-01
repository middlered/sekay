// Sekai.UserEventBreakTime
namespace Sekai;

class UserEventBreakTime
{
    public UserEventBreakTime()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TimeUtility.TimestampToDateTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TimeUtility.TimestampToDateTime(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B21;

    B10:

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TimeUtility.TimestampToDateTime(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B18;

    B17:

    B18:
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

}
