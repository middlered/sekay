// Sekai.UserPresentData
namespace Sekai;

class UserPresentData
{
    public UserPresentData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.DateTime.op_Subtraction(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public DateTime get_ExpiredTime()
    {
        return Result();
    }

    public TimeSpan get_Limit()
    {
        return Result();
    }

    public PresentReceiveStatus get_ReceiveStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B7;
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 == 0) goto B8;

    B5:
        System.DateTime.op_GreaterThanOrEqual(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        goto B5;
    }

    public UserResource get_UserResource()
    {
        return Result();
    }

    public void set_ExpiredTime(DateTime value)
    {
        return;
    }

    public void set_Limit(TimeSpan value)
    {
        return;
    }

    public void set_UserResource(UserResource value)
    {
        TailCall(Unresolved);
    }

}
