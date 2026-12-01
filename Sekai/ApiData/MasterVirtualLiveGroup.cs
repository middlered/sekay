// Sekai.ApiData.MasterVirtualLiveGroup
namespace Sekai.ApiData;

class MasterVirtualLiveGroup
{
    public MasterVirtualLiveGroup()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public bool get_IsSoloVirtualLive()
    {
        // cmp w8, #1
        return Result();
    }

    public VirtualLiveGroupType get_VirtualLiveGroupType()
    {
        return Result();
    }

    private void set_VirtualLiveGroupType(VirtualLiveGroupType value)
    {
        return;
    }

}
