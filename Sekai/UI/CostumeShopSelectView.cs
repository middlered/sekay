// Sekai.UI.CostumeShopSelectView
namespace Sekai.UI;

class CostumeShopSelectView
{
    public CostumeShopSelectView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CostumeShopSortFilterController>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CheckReadHistory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B19;
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B17;
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        goto B4;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B21;

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CreateItemListAll()
    {
        // Generated implementations: 5, 864 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterCostume3DShopItemMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        if (x22 == 0) goto B18;

    B8:
        if (w8 == 0) goto B21;

    B9:
        if (x23 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B38;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B142;
        if (x21 != 0) goto B26;
        goto B143;

    B17:
        UnresolvedCall();
        if (x22 != 0) goto B8;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B21:
        UnresolvedCall();
        goto B9;

    B142:
        UnresolvedCall();
        if (x21 != 0) goto B26;

    B143:
        if (w9 != 0) goto B144;
        UnresolvedCall();

    B144:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B149;
        if (x21 == 0) goto B150;

    B28:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B38;

    B146:
        if (x9 == 0) goto B147;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B152;
        if (ArmCondition.NE) goto B31;

    B147:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B41;
        goto B89;

    B149:
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B150:
        if (w9 != 0) goto B151;
        UnresolvedCall();

    B151:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B146;

    B38:
        UnresolvedCall();

    B152:
        CallIndirect(x9);
        if (x0 == 0) goto B89;

    B41:
        goto B43;

    B42:
        if (x21 == 0) goto B89;

    B43:
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        if (x21 == 0) goto B90;
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CostumeUtility.GetCostumeShopMainItem(/* … */);
        if (x0 == 0) goto B92;
        if (x8 == 0) goto B91;
        // cmp w9, w8
        if (ArmCondition.NE) goto B42;
        if (x21 == 0) goto B93;
        if (x0 == 0) goto B94;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        CallConstructor<CostumeShopCell.ViewData>(/* … */);
        if (x22 == 0) goto B100;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B67:
        if (x0 == 0) goto B96;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        UserDataManager.GetCostume3DShopItem(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        // cmp w25, #0
        if (ArmCondition.LE) goto B72;
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        if (x27 != 0) goto B73;
        goto B98;

    B72:
        if (x27 == 0) goto B98;

    B73:
        if (x8 != 0) goto B76;
        if (x8 != 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<CostumeShopColorCell.ViewData>(/* … */);
        if (x25 == 0) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B95;
        UnresolvedCall();
        goto B42;

    B79:
        if (x20 == 0) goto B87;

    B80:
        if (x9 == 0) goto B84;

    B82:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B85;
        if (ArmCondition.NE) goto B82;

    B84:
        UnresolvedCall();
        goto B86;

    B85:

    B86:
        CallIndirect(x8);

    B87:
        if (x19 != 0) goto B102;
        return;

    B89:
        UnresolvedCall();
        goto B101;

    B90:
        UnresolvedCall();
        goto B101;

    B91:
        UnresolvedCall();
        goto B101;

    B92:
        UnresolvedCall();
        goto B101;

    B93:
        UnresolvedCall();
        goto B101;

    B94:
        UnresolvedCall();
        goto B101;

    B95:
        UnresolvedCall();
        goto B101;

    B96:
        UnresolvedCall();
        goto B101;

    B97:
        UnresolvedCall();
        goto B101;

    B98:
        UnresolvedCall();
        goto B101;

    B99:
        UnresolvedCall();
        goto B101;

    B100:
        UnresolvedCall();

    B101:

    B102:
        UnresolvedCall();
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;

    B153:
        // cmp w1, #1
        if (ArmCondition.NE) goto B155;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B80;
        goto B87;

    B155:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CreateViewItem(TweenRotation newIconTween, ScreenLayerCostumeShop.ShopMode mode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B5:
        UnresolvedCall();
    }

    public void CreateViewList(CostumeSelectSortDropdown.CostumeSortKey sortKey, SortOrderBy sortOrderBy, ScreenLayerCostumeShop.FilterType filterType, Action<int> onFinish)
    {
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B23;
        CostumeShopSortFilterController.FilterCostumes(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        CostumeShopSortFilterController.SortCostumes(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        // cmp w8, #0
        UI.CustomTextMesh.SetActive(/* … */);
        if (x19 == 0) goto B21;
        if (x8 == 0) goto B23;
        CallIndirect(x8);

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B14;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadReadHistory()
    {
        ReadHistoryData.LoadFromStorage(/* … */);
        TailCall(Unresolved);
    }

    private void OnClickItem(CostumeShopCell cell)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x8 == 0) goto B6;

    B6:
        if (w8 == 0) goto B20;
        if (x23 == 0) goto B13;

    B19:
        if (x22 == 0) goto B16;

    B9:
        UI.ListView.OnExcuteAllCell(/* … */);
        CostumeShopCell.set_IsSelected(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        return;

    B20:
        UnresolvedCall();
        if (x23 != 0) goto B19;

    B13:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B16:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        return;
    }

    public override void OnInit(MasterGameCharacter masterCharacter, UnitType selectUnitType, CostumeSelectSortDropdown.CostumeSortKey sortKey, SortOrderBy sortOrderBy, ScreenLayerCostumeShop.FilterType filterType, Action<int> onFinishCreateViewList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        ReadHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        UI.CostumeShopSelectView.CreateItemListAll(/* … */);
        UI.CostumeShopSelectView.CreateViewList(/* … */);
        UI.CostumeShopSelectView.SelectFirstCell(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void OnPurchaseItem(CostumeShopCell cell)
    {
        return;
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B17;
        CostumeShopCell.Setup(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (w0 == 0) goto B11;
        CostumeShopCell.set_IsSelected(/* … */);

    B11:
        return;

    B12:
        if (w20 != 0) goto B11;
        CostumeShopCell.set_IsSelected(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public override void OnStart()
    {
        return;
    }

    public void SaveReadHistory()
    {
        if (x8 == 0) goto B5;
        UI.CostumeShopSelectView.UpdateReadHistory(/* … */);
        TailCall(Sekai.ReadHistoryData.SaveToStorage);

    B5:
        return;
    }

    public void SelectFirstCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        // cmp w21, #0
        if (x0 != 0) goto B5;

    B14:
        UnresolvedCall();

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);

    B13:
        return;
    }

    public void SetContentPosition(Vector2 pos)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B5:
        UnresolvedCall();
    }

    public void SetSelectedCellData(int id)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    private void ShowReleaseConditions(CostumeShopCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CostumeSelectInfoView.Setup);

    B7:
        UnresolvedCall();
    }

    private void UpdateReadHistory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B21;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B24;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B4;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B26;

    B21:
        UnresolvedCall();
        goto B26;

    B22:
        UnresolvedCall();
        goto B26;

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateSelectedCostumeInfo()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B4:
        UnresolvedCall();
    }

    public void UpdateSelectedCostumeInfo(string info)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    public CostumeShopCell.ViewData get_SelectedCellData()
    {
        return Result();
    }

}
