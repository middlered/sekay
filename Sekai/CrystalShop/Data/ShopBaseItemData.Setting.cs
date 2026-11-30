// Sekai.CrystalShop.Data.ShopBaseItemData.Setting
namespace Sekai.CrystalShop.Data;

class ShopBaseItemData.Setting
{
    public Setting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public int get_Amount()
    {
        return Result();
    }

    public string get_AssetBundleName()
    {
        return Result();
    }

    public List<int> get_CharacterIdList()
    {
        return Result();
    }

    public BillingShopItemExchangeCostResourceType get_CostResourceType()
    {
        return Result();
    }

    public List<ShopBaseItemData.Setting.PackDetailSetting> get_DetailSettings()
    {
        return Result();
    }

    public long get_EndAt()
    {
        return Result();
    }

    public DateTime get_EndDateTime()
    {
        return Result();
    }

    public ShopBaseItemData.Setting.ExtensionSetting get_Extensions()
    {
        return Result();
    }

    public bool get_IsLiveMissionPass()
    {
        // cmp w8, #0xa
        return Result();
    }

    public int get_PackageTotalAmount()
    {
        return Result();
    }

    public int get_Price()
    {
        return Result();
    }

    public string get_ProductId()
    {
        return Result();
    }

    public string get_ProductName()
    {
        return Result();
    }

    public int get_PurchaseCount()
    {
        return Result();
    }

    public BillablePurchaseOptionType get_PurchaseOptionType()
    {
        return Result();
    }

    public string get_Sentence()
    {
        return Result();
    }

    public ShopBaseItemData.Setting.BillingServerSetting get_ServerSetting()
    {
        return Result();
    }

    public BillingShopItemType get_ShopItemType()
    {
        return Result();
    }

    public ShopBaseItemData.Setting.TermProductWebPaymentStateType get_TermProductWebPaymentState()
    {
        return Result();
    }

    public int get_billingShopItemGroupId()
    {
        return Result();
    }

    public int get_billingShopItemId()
    {
        return Result();
    }

    public void set_Amount(int value)
    {
        return;
    }

    public void set_AssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_CharacterIdList(List<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_CostResourceType(BillingShopItemExchangeCostResourceType value)
    {
        return;
    }

    public void set_DetailSettings(List<ShopBaseItemData.Setting.PackDetailSetting> value)
    {
        TailCall(Unresolved);
    }

    public void set_EndAt(long value)
    {
        return;
    }

    public void set_EndDateTime(DateTime value)
    {
        return;
    }

    public void set_Extensions(ShopBaseItemData.Setting.ExtensionSetting value)
    {
        TailCall(Unresolved);
    }

    public void set_PackageTotalAmount(int value)
    {
        return;
    }

    public void set_Price(int value)
    {
        return;
    }

    public void set_ProductId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ProductName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_PurchaseCount(int value)
    {
        return;
    }

    public void set_PurchaseOptionType(BillablePurchaseOptionType value)
    {
        return;
    }

    public void set_Sentence(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ServerSetting(ShopBaseItemData.Setting.BillingServerSetting value)
    {
        TailCall(Unresolved);
    }

    public void set_ShopItemType(BillingShopItemType value)
    {
        return;
    }

    public void set_TermProductWebPaymentState(ShopBaseItemData.Setting.TermProductWebPaymentStateType value)
    {
        return;
    }

    public void set_billingShopItemGroupId(int value)
    {
        return;
    }

    public void set_billingShopItemId(int value)
    {
        return;
    }

}
