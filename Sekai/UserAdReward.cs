// Sekai.UserAdReward
namespace Sekai;

class UserAdReward
{
    public UserAdReward()
    {
        TailCall(System.Object..ctor);
    }

    public bool IsDateChange()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.IsDateChange);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsDateChange);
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

    public void UpdateDateTime()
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

    public DateTime get_LastPlayStartDateTime()
    {
        return Result();
    }

    public DateTime get_LastRewardedDateTime()
    {
        return Result();
    }

    private void set_LastPlayStartDateTime(DateTime value)
    {
        return;
    }

    private void set_LastRewardedDateTime(DateTime value)
    {
        return;
    }

}
