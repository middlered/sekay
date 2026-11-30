// Sekai.MasterVirtualShopItem
namespace Sekai;

class MasterVirtualShopItem
{
    public MasterVirtualShopItem()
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

    public VirtualShopItemType get_VirtualShopItemType()
    {
        return Result();
    }

    private void set_VirtualShopItemType(VirtualShopItemType value)
    {
        return;
    }

}
