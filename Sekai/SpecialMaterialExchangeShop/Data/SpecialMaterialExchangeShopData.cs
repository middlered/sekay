// Sekai.SpecialMaterialExchangeShop.Data.SpecialMaterialExchangeShopData
namespace Sekai.SpecialMaterialExchangeShop.Data;

class SpecialMaterialExchangeShopData
{
    public SpecialMaterialExchangeShopData(MasterMaterialExchangeSummary master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<ExchangeShop.Data.ExchangeShopTabCellDataBase>(/* … */);
        UnresolvedCall();
        SpecialMaterialExchangeShop.Data.SpecialMaterialExchangeShopData.GetExchangeItemList(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private string GetCostImageName(MasterMaterialExchangeCost cost)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B7:
        if (x8 == 0) goto B9;
        return Result();

    B9:
        UnresolvedCall();
    }

    private List<ExchangeShopCell.ViewData> GetExchangeItemList()
    {
        // Generated implementations: 1, 304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B26;
        if (x0 == 0) goto B27;
        UserDataManager.GetMaterialExchange(/* … */);
        UnresolvedCall();
        CallConstructor<ExchangeShopCell.ViewData>(/* … */);
        if (x23 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B18;
        if (x24 == 0) goto B20;
        if (w8 == 0) goto B20;

    B18:
        if (x19 == 0) goto B29;
        UnresolvedCall();
        goto B5;

    B20:
        if (x0 == 0) goto B30;
        UnresolvedCall();
        goto B5;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        if (x19 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        return Result();

    B25:
        UnresolvedCall();
        goto B31;

    B26:
        UnresolvedCall();
        goto B31;

    B27:
        UnresolvedCall();
        goto B31;

    B28:
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshItemListData()
    {
        SpecialMaterialExchangeShop.Data.SpecialMaterialExchangeShopData.GetExchangeItemList(/* … */);
        TailCall(Unresolved);
    }

    public List<ExchangeShopCell.ViewData> get_ExchangeItemList()
    {
        return Result();
    }

    public SpecialMaterialExchangeShopTabCellData get_TabData()
    {
        return Result();
    }

    private void set_ExchangeItemList(List<ExchangeShopCell.ViewData> value)
    {
        TailCall(Unresolved);
    }

}
