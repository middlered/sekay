// Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>
namespace Sekai;

class ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>
{
    protected ScreenLayerMusicShopBase()
    {
        TailCall(Sekai.ScreenLayerAreaShopBase..ctor);
    }

    private void CheckReadHistory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        goto B5;

    B4:

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        goto B8;

    B7:

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        UnresolvedCall();
        goto B14;

    B12:

    B13:
        UnresolvedCall();

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B35;
        if (x0 == 0) goto B33;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        goto B12;

    B27:

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if (x19 != 0) goto B37;
        // cmp x9, x8
        if (ArmCondition.NE) goto B39;
        return;

    B33:
        UnresolvedCall();
        goto B38;

    B34:
        UnresolvedCall();
        goto B38;

    B35:
        UnresolvedCall();
        goto B38;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        goto B28;

    B55:
        UnresolvedCall();
        goto B40;
        if (w1 == 0) goto B40;
        UnresolvedCall();
    }

    protected virtual void CreateViewData()
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B80;

    B2:

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();
        goto B83;

    B82:

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B52;
        MusicShop.FilteredData.SetData<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B44;

    B11:
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B132;
        UnresolvedCall();

    B132:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B134;
        UnresolvedCall();

    B134:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        MusicShopUtility.GetViewDataListByFilteredData<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B57;
        MusicShopUtility.GetViewDataListBySortData<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        UnresolvedCall();
        goto B21;

    B19:

    B20:
        UnresolvedCall();

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if ((w9 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B88;

    B76:
        if ((w9 & (1UL << 0)) != 0) goto B88;

    B26:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B48;
        _ = MusicShop.SortData.IsMusicDifficulty;
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B50;
        goto B34;

    B33:

    B34:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        goto B19;

    B36:

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        if (x22 != 0) goto B59;
        // cmp w23, #7
        if (ArmCondition.EQ) goto B92;
        if (w23 != 0) goto B45;

    B92:
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B136;
        UnresolvedCall();

    B136:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B122;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w0 & (1UL << 0)) == 0) goto B137;
        UnresolvedCall();
        if (x22 == 0) goto B123;
        if ((w9 & (1UL << 31)) != 0) goto B100;

    B100:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B124;
        if ((w9 & (1UL << 31)) != 0) goto B103;

    B103:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        goto B42;

    B137:
        if ((w8 & (1UL << 0)) != 0) goto B138;
        UnresolvedCall();

    B138:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B42;
        if (x8 == 0) goto B126;
        if (x0 == 0) goto B127;
        _ = MusicShop.SortData.IsMusicDifficulty;
        if (w0 == 0) goto B114;
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B60;
        goto B115;

    B114:

    B115:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B117;
        UnresolvedCall();

    B117:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B128;
        if ((w9 & (1UL << 31)) != 0) goto B120;

    B120:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);

    B42:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B121;
        UnityEngine.GameObject.SetActive(/* … */);

    B44:
        ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.CheckReadHistory(/* … */);

    B45:
        // cmp x9, x8
        if (ArmCondition.NE) goto B54;
        return;

    B47:
        UnresolvedCall();
        goto B61;

    B48:
        UnresolvedCall();
        goto B61;

    B49:
        UnresolvedCall();
        goto B61;

    B50:
        UnresolvedCall();
        goto B61;

    B51:
        UnresolvedCall();
        goto B61;

    B52:
        UnresolvedCall();
        goto B61;

    B53:
        UnresolvedCall();
        goto B61;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        goto B61;

    B56:
        UnresolvedCall();
        goto B61;

    B57:
        UnresolvedCall();
        goto B61;

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B121:
        UnresolvedCall();
        goto B61;

    B122:
        UnresolvedCall();
        goto B61;

    B123:
        UnresolvedCall();
        goto B61;

    B124:
        UnresolvedCall();
        goto B61;

    B125:
        UnresolvedCall();
        goto B61;

    B126:
        UnresolvedCall();
        goto B61;

    B127:
        UnresolvedCall();
        goto B61;

    B128:
        UnresolvedCall();
        goto B61;

    B129:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B68:
        UnresolvedCall();

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        goto B37;

    B79:
        UnresolvedCall();
        goto B68;
        if (w1 == 0) goto B68;
        UnresolvedCall();
    }

    private AreaShopUnitSelector.Item GetSelectorType(MusicTag musicTag)
    {
        // cmp w8, #6
        if (ArmCondition.HI) goto B2;
        return Result();

    B2:
        return Result();
    }

    protected virtual bool IsFilteredByMusicVideo(T data, MusicVideoFilterKey musicVideoFilterKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w10 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        goto B5;

    B4:

    B5:
        if ((w10 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        goto B8;

    B7:

    B8:
        // cmp w8, #0
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicUtility.IsTargetMusicItem(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        return Result();

    B12:
        UnresolvedCall();
    }

    protected virtual bool IsTargetViewData(T data)
    {
        if ((w10 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B3;

    B2:

    B3:
        if ((w10 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B6;

    B5:

    B6:
        // cmp w8, #0
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = MasterMusicAllModel.Id;
        // cmp w0, w8
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void LoadReadHistory()
    {
        ReadHistoryData.LoadFromStorage(/* … */);
        TailCall(Unresolved);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        ScreenLayerAreaShopBase.OnBoot(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 == 0) goto B19;
        // cmp w11, w10
        if (ArmCondition.LO) goto B19;
        // cmp x9, x0
        if (ArmCondition.EQ) goto B20;

    B19:

    B17:
        UnresolvedCall();
        CallConstructor<MusicShop.MusicShopSortFilterData>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 == 0) goto B5;
        MusicShop.MusicShopSortFilterData.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B20:
        goto B17;

    B5:
        UnresolvedCall();
    }

    private void OnChangeDifficulty(MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B3;
        MusicShop.MusicShopSortFilterData.Save(/* … */);
        TailCall(Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.RefreshViewData);

    B3:
        UnresolvedCall();
    }

    private void OnChangeSortOrder(SortOrderBy sortOrder)
    {
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B3;
        MusicShop.MusicShopSortFilterData.Save(/* … */);
        TailCall(Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.RefreshViewData);

    B3:
        UnresolvedCall();
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MusicShop.FilteredData.SetData<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        TailCall(Sekai.MusicShopFilterDialog.Setup);

    B10:
        UnresolvedCall();
    }

    private void OnCloseFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B12;

    B3:
        if (x0 == 0) goto B13;
        MusicShopFilterDialog.GetFilteredData(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.RefreshViewData(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = MusicShop.FilteredData.FilteredMusic;
        if (x20 == 0) goto B13;
        UIPartsFilterButton.set_Filter(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.MusicShop.MusicShopSortFilterData.Save);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B3;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        ScreenLayerAreaShopBase.OnInitComponent(/* … */);
        ReadHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.SetupFilterContent(/* … */);
        ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.SetupSortContent(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        AreaShopUnitSelector.set_OnSelectCell(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, #6
        if (ArmCondition.HI) goto B8;
        goto B9;

    B8:

    B9:
        if (x0 == 0) goto B14;
        AreaShopUnitSelector.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B14:
        UnresolvedCall();
    }

    private void OnSorted(SortType sortType)
    {
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B3;
        MusicShop.MusicShopSortFilterData.Save(/* … */);
        ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.SetSortView(/* … */);
        TailCall(Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.RefreshViewData);

    B3:
        UnresolvedCall();
    }

    private void OnTabSelectedIndexChanged(int index)
    {
        // cmp w1, #3
        if (ArmCondition.GT) goto B33;
        // cmp w1, #1
        if (ArmCondition.GT) goto B36;
        if (w1 == 0) goto B14;
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        goto B26;

    B33:
        // cmp w1, #5
        if (ArmCondition.GT) goto B38;
        // cmp w1, #4
        if (ArmCondition.EQ) goto B17;
        // cmp w1, #5
        if (ArmCondition.NE) goto B27;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        goto B26;

    B36:
        // cmp w1, #2
        if (ArmCondition.EQ) goto B20;
        // cmp w1, #3
        if (ArmCondition.NE) goto B27;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        goto B26;

    B38:
        // cmp w1, #6
        if (ArmCondition.EQ) goto B23;
        // cmp w1, #7
        if (ArmCondition.NE) goto B27;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        goto B26;

    B14:
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        goto B26;

    B17:
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        goto B26;

    B20:
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        goto B26;

    B23:
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;

    B26:

    B27:
        TailCall(Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.RefreshViewData);

    B28:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x8 == 0) goto B2;
        ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.UpdateReadHistory(/* … */);
        ReadHistoryData.SaveToStorage(/* … */);

    B2:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    protected void RefreshViewData(bool keepScroll = true)
    {
        CallIndirect(x9);
        if ((w20 & (1UL << 0)) == 0) goto B12;
        if (x0 == 0) goto B10;
        UI.ListView.GetContentPosition(/* … */);
        goto B6;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:

    B6:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B10:
        UnresolvedCall();
    }

    private void SaveReadHistory()
    {
        if (x8 == 0) goto B5;
        ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.UpdateReadHistory(/* … */);
        TailCall(Sekai.ReadHistoryData.SaveToStorage);

    B5:
        return;
    }

    private void SetFilterButton()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        _ = MusicShop.FilteredData.FilteredMusic;
        if (x19 == 0) goto B4;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B4:
        UnresolvedCall();
    }

    private void SetSortView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B21;
        MusicShopDifficultySortContent.Show(/* … */);
        goto B15;

    B13:
        if (x0 == 0) goto B21;
        MusicShopDifficultySortContent.Hide(/* … */);

    B15:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        TailJumpIndirect(x2);

    B21:
        UnresolvedCall();
    }

    private void SetupFilterContent()
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = MusicShop.FilteredData.FilteredMusic;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B15;
        UIPartsFilterButton.Setup(/* … */);
        if (x0 == 0) goto B15;
        FreeWordFilterContent.Clear(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        FreeWordFilterContent.SetText(/* … */);

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    private void SetupSortContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        MusicShop.MusicShopSortDropdown.Setup(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        UIPartsSortOrder.Setup(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        MusicShopDifficultySortContent.Setup(/* … */);
        TailCall(Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.SetSortView);

    B12:
        UnresolvedCall();
    }

    private void UpdateReadHistory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        goto B5;

    B4:

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        UnresolvedCall();

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (x9 == 0) goto B32;
        if (x0 == 0) goto B30;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B33;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B9;

    B24:

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        if (x19 != 0) goto B36;
        // cmp x9, x8
        if (ArmCondition.NE) goto B38;
        return;

    B30:
        UnresolvedCall();
        goto B37;

    B31:
        UnresolvedCall();
        goto B37;

    B32:
        UnresolvedCall();
        goto B37;

    B33:
        UnresolvedCall();
        goto B37;

    B34:
        UnresolvedCall();
        goto B37;

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        goto B25;

    B57:
        UnresolvedCall();
        goto B39;
        if (w1 == 0) goto B39;
        UnresolvedCall();
    }

}
