// Sekai.ScreenLayerStampShop
namespace Sekai;

class ScreenLayerStampShop
{
    public ScreenLayerStampShop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerAreaShopBase..ctor);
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

    private void CreateStampDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 == 0) goto B48;
        if (x26 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        goto B39;

    B37:
        UnresolvedCall();

    B38:
        // cmp w27, w8
        if (ArmCondition.GE) goto B29;

    B39:
        if (x21 == 0) goto B48;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterShopItem(/* … */);
        if (x0 == 0) goto B48;
        if (w8 == 0) goto B44;
        TimeUtility.IsWithinTime(/* … */);
        if (w0 == 0) goto B38;
        goto B45;

    B44:
        UnresolvedCall();
        TimeUtility.IsWithinTime(/* … */);
        if (w0 == 0) goto B38;

    B45:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B48;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B38;
        if (x8 == 0) goto B48;
        if (w9 == 0) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B48;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterStamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B48;
        if (x0 == 0) goto B48;
        UserDataManager.GetStamp(/* … */);
        if (x0 != 0) goto B38;
        UnresolvedCall();
        CallConstructor<StampShopCellViewData>(/* … */);
        if (x24 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B37;

    B48:
        UnresolvedCall();

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private void CreateViewData(UnitType unitType)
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
        if (x21 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #7
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B69;
        if (w9 == 0) goto B70;
        if (x20 != 0) goto B74;
        goto B71;

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B74;

    B70:
        UnresolvedCall();
        if (x20 != 0) goto B74;

    B71:
        if (w10 != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B74:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);

    B14:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;
        if (w8 != 0) goto B63;
        if (x8 == 0) goto B65;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B94;
        if (w8 != 0) goto B63;
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        if (x20 != 0) goto B81;
        if (w10 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B81:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B62;

    B26:
        if (x8 == 0) goto B65;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B101;
        if (w8 != 0) goto B63;
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        if (x1 != 0) goto B88;
        if (w10 != 0) goto B87;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B88:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        if (x1 != 0) goto B93;
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B93:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B62;

    B94:
        if (w9 != 0) goto B96;
        UnresolvedCall();

    B96:
        if (x1 != 0) goto B100;
        if (w10 != 0) goto B99;
        UnresolvedCall();

    B99:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B100:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B62;

    B101:
        if (w9 != 0) goto B103;
        UnresolvedCall();

    B103:
        if (x20 != 0) goto B107;
        if (w10 != 0) goto B106;
        UnresolvedCall();

    B106:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B107:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x21 != 0) goto B61;
        if (w9 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B61:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B62:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B63:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerStampShop.CheckReadHistory);

    B65:
        UnresolvedCall();
    }

    private void CreateViewData(int tabIndex)
    {
        // cmp w1, #7
        if (ArmCondition.HI) goto B2;
        TailCall(Sekai.ScreenLayerStampShop.CreateViewData);

    B2:
        return;
    }

    private void LoadReadHistory()
    {
        ReadHistoryData.LoadFromStorage(/* … */);
        TailCall(Unresolved);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayerAreaShopBase.OnBoot(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnChangeSortFilter(StampShopSortDropdown.SortKey sortKey)
    {
        if (x0 == 0) goto B2;
        _ = AreaShopUnitSelector.CurrentSelectedIndex;
        TailCall(Sekai.ScreenLayerStampShop.OnTabSelectedIndexChanged);

    B2:
        UnresolvedCall();
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.CharacterFilterDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void OnClickSortOrder(SortOrderBy sortOrderType)
    {
        if (x0 == 0) goto B2;
        _ = AreaShopUnitSelector.CurrentSelectedIndex;
        TailCall(Sekai.ScreenLayerStampShop.OnTabSelectedIndexChanged);

    B2:
        UnresolvedCall();
    }

    private void OnCloseFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B11;

    B3:
        if (x0 == 0) goto B15;
        CharacterFilterDialog.GetCheckedIds(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        CharacterFilterDialog.GetOtherChecked(/* … */);
        if (x0 == 0) goto B15;
        _ = AreaShopUnitSelector.CurrentSelectedIndex;
        ScreenLayerStampShop.OnTabSelectedIndexChanged(/* … */);
        if (x8 == 0) goto B15;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B12;
        // cmp w8, #0
        goto B13;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B3;

    B11:
        return;

    B12:

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B15:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        TailCall(Sekai.ScreenLayerAreaShopBase.OnExitStart);
    }

    protected override void OnExited()
    {
        TailCall(Sekai.ScreenLayerStampShop.UnloadAssetBundle);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private void OnFinishedResultDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        ScreenLayerStampShop.RefreshViewData(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerStampShop.RefreshViewData(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerInsertNoti.Execute);

    B8:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerAreaShopBase.OnInitComponent(/* … */);
        ReadHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        CharacterUtility.GetAllCharacterIds(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B22;
        // cmp w9, #0x1a
        if (ArmCondition.NE) goto B11;
        // cmp w9, #0
        goto B12;

    B11:

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B22;
        UIPartsFilterButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        AreaShopUnitSelector.set_OnSelectCell(/* … */);
        if (x0 == 0) goto B22;
        AreaShopUnitSelector.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UIPartsSortOrder.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        StampShopSortDropdown.Setup(/* … */);
        ScreenLayerStampShop.CreateStampDataList(/* … */);
        ScreenLayerStampShop.CreateViewData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UI.ListView.CreateViewItem(/* … */);
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B22:
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnPurchaseItem(StampShopCell cell)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B20;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B14;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B9:
        if (x19 == 0) goto B20;
        _ = StampShopCell.ImageTexture;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x20 == 0) goto B20;
        StampShopResultSubWindowDialog.Setup(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        TailCall(AdjustManager.TrackEvent);

    B20:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        TailCall(Sekai.ScreenLayerAreaShopBase.OnScreenStart);
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B14;
        // cmp w11, w10
        if (ArmCondition.LO) goto B14;
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        StampShopCell.Setup(/* … */);
        if (x21 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnresolvedCall();

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnTabSelectedIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        // cmp w20, #7
        if (ArmCondition.LS) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        // cmp w20, #7
        if (ArmCondition.HI) goto B2;

    B5:
        ScreenLayerStampShop.CreateViewData(/* … */);
        if (x8 == 0) goto B11;

    B6:
        if (x0 == 0) goto B11;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B11;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B11:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x8 == 0) goto B2;
        ScreenLayerStampShop.UpdateReadHistory(/* … */);
        ReadHistoryData.SaveToStorage(/* … */);

    B2:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void RefreshList()
    {
        if (x0 == 0) goto B2;
        _ = AreaShopUnitSelector.CurrentSelectedIndex;
        TailCall(Sekai.ScreenLayerStampShop.OnTabSelectedIndexChanged);

    B2:
        UnresolvedCall();
    }

    private void RefreshViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetShop(/* … */);
        UnresolvedCall();
        ScreenLayerStampShop.CreateStampDataList(/* … */);
        if (x0 == 0) goto B6;
        _ = AreaShopUnitSelector.CurrentSelectedIndex;
        ScreenLayerStampShop.OnTabSelectedIndexChanged(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.ListView.SetClampPosition);

    B6:
        UnresolvedCall();
    }

    private void SaveReadHistory()
    {
        if (x8 == 0) goto B5;
        ScreenLayerStampShop.UpdateReadHistory(/* … */);
        TailCall(Sekai.ReadHistoryData.SaveToStorage);

    B5:
        return;
    }

    private void UnloadAssetBundle()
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetStampBundleName(/* … */);
        if (x20 == 0) goto B22;
        AssetManager.Dispose(/* … */);
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x19 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B20;
        // cmp w2, #1
        if (ArmCondition.LT) goto B21;
        System.Array.Clear(/* … */);
        goto B21;

    B20:

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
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

    private bool get__isFiltering()
    {
        if (x8 == 0) goto B8;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B7;
        // cmp w8, #0
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 11.
}
