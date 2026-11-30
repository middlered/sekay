// Sekai.BillingRefundPenalty
namespace Sekai;

class BillingRefundPenalty
{
    public BillingRefundPenalty()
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

    private void set_EndTime(DateTime value)
    {
        return;
    }

}
