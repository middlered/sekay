// Sekai.UserBillingRefund
namespace Sekai;

class UserBillingRefund
{
    public UserBillingRefund()
    {
        TailCall(System.Object..ctor);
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

    public BillingRefundStatus get_RefundStatus()
    {
        return Result();
    }

    public void set_RefundStatus(BillingRefundStatus value)
    {
        return;
    }

}
