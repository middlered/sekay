// Sekai.PrivateRoomNumberPayload
namespace Sekai;

class PrivateRoomNumberPayload
{
    public PrivateRoomNumberPayload()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public LiveRuleType get_LiveRuleType()
    {
        return Result();
    }

    public PrivateRoomType get_PrivateRoomType()
    {
        return Result();
    }

    private void set_LiveRuleType(LiveRuleType value)
    {
        return;
    }

    private void set_PrivateRoomType(PrivateRoomType value)
    {
        return;
    }

}
