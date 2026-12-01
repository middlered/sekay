// Sekai.MaterialExchangeSelectedMaterialData
namespace Sekai;

class MaterialExchangeSelectedMaterialData
{
    static MaterialExchangeSelectedMaterialData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MaterialExchangeSelectedMaterialData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MaterialExchangeSelectedMaterialData.Clear);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MaterialExchangeSelectedMaterialData.ClearSelectedCost(/* … */);
        TailCall(Sekai.MaterialExchangeSelectedMaterialData.ClearSelectedCost);
    }

    public void ClearExchangeItem()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.MaterialExchangeSelectedMaterialData.ClearSelectedCost);
    }

    private void ClearSelectedCost()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
    }

    public void SelectExchangeCost(MasterMaterialExchangeCost cost, Vector2 scrollPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        ApiData.MasterMaterialExchangeCost.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B4:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B6:
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public void SelectExchangeItem(ExchangeShopCell.ViewData shopCellViewData)
    {
        TailCall(Unresolved);
    }

    public void SelectExchangeMeans(MasterMaterialExchange materialExchange, ExchangeShopCell.CostViewData currentCostViewData, int exchangeMeansIndex)
    {
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    public void SetExchangeCount(int count)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void SetExchangeItemListScrollPosition(Vector2 scrollPosition)
    {
        return;
    }

    public Vector2 get_CostSelectDialogScrollPosition()
    {
        return Result();
    }

    public MasterMaterialExchangeCost get_CurrentCost()
    {
        return Result();
    }

    public ExchangeShopCell.CostViewData get_CurrentCostViewData()
    {
        return Result();
    }

    public int get_CurrentExchangeCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public int get_CurrentExchangeMeansIndex()
    {
        return Result();
    }

    public ExchangeShopCell.ViewData get_CurrentShopCellViewData()
    {
        return Result();
    }

    public Vector2 get_ExchangeItemListScrollPosition()
    {
        return Result();
    }

    public MasterMaterialExchange get_MaterialExchange()
    {
        return Result();
    }

    private void set_CostSelectDialogScrollPosition(Vector2 value)
    {
        return;
    }

    private void set_CurrentCost(MasterMaterialExchangeCost value)
    {
        TailCall(Unresolved);
    }

    private void set_CurrentCostViewData(ExchangeShopCell.CostViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_CurrentExchangeMeansIndex(int value)
    {
        return;
    }

    private void set_CurrentShopCellViewData(ExchangeShopCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_ExchangeItemListScrollPosition(Vector2 value)
    {
        return;
    }

    private void set_MaterialExchange(MasterMaterialExchange value)
    {
        TailCall(Unresolved);
    }

}
