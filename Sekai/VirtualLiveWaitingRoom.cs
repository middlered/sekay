// Sekai.VirtualLiveWaitingRoom
namespace Sekai;

class VirtualLiveWaitingRoom
{
    public VirtualLiveWaitingRoom()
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

    public DateTime get_EndTime()
    {
        return Result();
    }

    public DateTime get_StartTime()
    {
        return Result();
    }

    private void set_EndTime(DateTime value)
    {
        return;
    }

    private void set_StartTime(DateTime value)
    {
        return;
    }

}
