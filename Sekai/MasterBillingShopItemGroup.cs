// Sekai.MasterBillingShopItemGroup
namespace Sekai;

class MasterBillingShopItemGroup
{
    public MasterBillingShopItemGroup()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public MasterBillingShopItem[] get_GetMasterBillingShopItems()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        Utility.CrystalShopUtility.GetMasterBillingShopItems(/* … */);
        UnresolvedCall();
        return Result();
    }

}
