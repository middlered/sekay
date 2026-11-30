// Sekai.MasterVirtualLiveCheerMessage
namespace Sekai;

class MasterVirtualLiveCheerMessage
{
    public MasterVirtualLiveCheerMessage()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public VirtualLiveMessageSize get_MessageSize()
    {
        return Result();
    }

    public CheerMessageResourceType get_ResourceType()
    {
        return Result();
    }

    public VirtualLiveType get_VirtualLiveType()
    {
        return Result();
    }

    private void set_MessageSize(VirtualLiveMessageSize value)
    {
        return;
    }

    private void set_ResourceType(CheerMessageResourceType value)
    {
        return;
    }

    private void set_VirtualLiveType(VirtualLiveType value)
    {
        return;
    }

}
