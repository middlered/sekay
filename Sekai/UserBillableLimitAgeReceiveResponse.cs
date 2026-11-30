// Sekai.UserBillableLimitAgeReceiveResponse
namespace Sekai;

class UserBillableLimitAgeReceiveResponse
{
    public UserBillableLimitAgeReceiveResponse()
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

    public BillableLimitAgeType get_AgeStatus()
    {
        return Result();
    }

    private void set_AgeStatus(BillableLimitAgeType value)
    {
        return;
    }

}
