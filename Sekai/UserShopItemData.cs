// Sekai.UserShopItemData
namespace Sekai;

class UserShopItemData
{
    public UserShopItemData()
    {
        TailCall(System.Object..ctor);
    }

    private MasterBiilingProduct GetBillingProduct(MasterBillingShopItem masterBillingShopItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.MasterDataManager.GetMasterBillingProduct);

    B10:
        UnresolvedCall();
    }

    private MasterBiilingProduct GetZenpayBillingProduct(int billingProductGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterBillingProduct);

    B4:
        UnresolvedCall();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B9;
        UserShopItemData.GetBillingProduct(/* … */);
        if (x0 == 0) goto B7;
        goto B8;

    B7:

    B8:

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public int get_ProductPrimaryKey()
    {
        return Result();
    }

    public BillingProductStatusEnum get_ProductStatus()
    {
        return Result();
    }

    public int get_Seq()
    {
        return Result();
    }

    public BillingShopItemType get_ShopItemType()
    {
        return Result();
    }

    private void set_ProductPrimaryKey(int value)
    {
        return;
    }

    public void set_ProductStatus(BillingProductStatusEnum value)
    {
        return;
    }

    public void set_Seq(int value)
    {
        return;
    }

    public void set_ShopItemType(BillingShopItemType value)
    {
        return;
    }

}
