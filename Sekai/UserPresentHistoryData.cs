// Sekai.UserPresentHistoryData
namespace Sekai;

class UserPresentHistoryData
{
    public UserPresentHistoryData()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public DateTime get_ReceiveDate()
    {
        return Result();
    }

    public UserResource get_UserResource()
    {
        return Result();
    }

    private void set_ReceiveDate(DateTime value)
    {
        return;
    }

    private void set_UserResource(UserResource value)
    {
        TailCall(Unresolved);
    }

}
