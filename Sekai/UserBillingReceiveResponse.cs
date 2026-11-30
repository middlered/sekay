// Sekai.UserBillingReceiveResponse
namespace Sekai;

class UserBillingReceiveResponse
{
    public UserBillingReceiveResponse()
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

    public void SetErrorCode(string errorCode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public BillingErrorCode get_ErrorCode()
    {
        return Result();
    }

    public int get_HttpStatusCode()
    {
        return Result();
    }

    public BillingStatus get_Status()
    {
        return Result();
    }

    private void set_ErrorCode(BillingErrorCode value)
    {
        return;
    }

    public void set_HttpStatusCode(int value)
    {
        return;
    }

    private void set_Status(BillingStatus value)
    {
        return;
    }

}
