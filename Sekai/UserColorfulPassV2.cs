// Sekai.UserColorfulPassV2
namespace Sekai;

class UserColorfulPassV2
{
    public UserColorfulPassV2()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public int get_ColorfulPassId()
    {
        return Result();
    }

    public DateTime get_ContinuousBuyHighTierExpiredAt()
    {
        return Result();
    }

    public DateTime get_ExpiredAt()
    {
        return Result();
    }

    public bool get_HasColorfulPass()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 == 0) goto B6;

    B3:
        TailCall(System.DateTime.op_GreaterThanOrEqual);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        goto B3;
    }

    public bool get_IsBeforeContinuousExpiredAt()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 == 0) goto B6;

    B3:
        TailCall(System.DateTime.op_GreaterThanOrEqual);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        goto B3;
    }

    public bool get_IsUnPurchased()
    {
        // cmp x8, #0
        return Result();
    }

    private void set_ContinuousBuyHighTierExpiredAt(DateTime value)
    {
        return;
    }

    private void set_ExpiredAt(DateTime value)
    {
        return;
    }

}
