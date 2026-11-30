// Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentRecordList
namespace Sekai.Mysekai.ContentList;

class SiteEditCustomFixtureOrnamentRecordList
{
    public SiteEditCustomFixtureOrnamentRecordList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private List<MysekaiMusicRecordModel> CreateCellDataList()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B82;
        if (x24 == 0) goto B82;
        // cmp w8, #1
        if (ArmCondition.LT) goto B81;
        goto B8;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B7:
        // cmp x20, x8
        if (ArmCondition.GE) goto B81;

    B8:
        if (x28 == 0) goto B61;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMusicRecordModel>(/* … */);
        if (x23 == 0) goto B82;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B82;
        _ = MasterMusicVocalModel.Id;
        Mysekai.MysekaiMusicRecordModel.SetupMusicVocalInfo(/* … */);
        if (x0 == 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B82;
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B82;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if (x0 != 0) goto B26;

    B24:
        UnresolvedCall();
        goto B85;

    B25:
        if (x23 == 0) goto B24;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x23 == 0) goto B57;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMusicRecordModel>(/* … */);
        if (x24 == 0) goto B58;
        _ = MasterMusicVocalModel.Id;
        if (x23 == 0) goto B59;
        Mysekai.MysekaiMusicRecordModel.SetupMusicVocalInfo(/* … */);
        _ = Mysekai.MysekaiMusicRecordModel.IsMusicAssetVariant;
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x22 == 0) goto B60;
        UnresolvedCall();
        goto B25;

    B45:
        if (x24 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x23 != 0) goto B83;
        // cmp w25, #9
        if (ArmCondition.EQ) goto B6;
        if (w25 == 0) goto B6;
        goto B81;

    B57:
        UnresolvedCall();
        goto B85;

    B58:
        UnresolvedCall();
        goto B85;

    B59:
        UnresolvedCall();
        goto B85;

    B60:
        UnresolvedCall();
        goto B85;

    B61:
        UnresolvedCall();
        goto B85;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        CP.LogUtility.LogException(/* … */);
        goto B7;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;

    B78:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B46;
        goto B53;

    B81:
        return Result();

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        UnresolvedCall();

    B85:
        goto B86;

    B86:
        UnresolvedCall();
        goto B88;

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        TailCall(Unresolved);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private IEnumerable<MysekaiMusicRecordModel> GetFilteredCellDataList(List<MysekaiMusicRecordModel> cellDataList)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;

    B2:
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (w8 == 0) goto B12;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B2;

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;
    }

    private string GetSortTypeAlphabeticalOrderOrderValue(MysekaiMusicRecordModel recordModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x9, #0
        return Result();

    B4:
        // cmp x9, #0
        return Result();
    }

    private int GetSortTypeDefaultOrderValue(MysekaiMusicRecordModel recordModel)
    {
        if (x1 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private long GetSortTypeGetOrderValue(MysekaiMusicRecordModel recordModel)
    {
        if (x1 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    protected override bool HasCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void Initialize(Action<MysekaiMusicRecordModel, int> onSelectCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        Mysekai.ContentList.ContentListSortDropDown.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        UIPartsFilterButton.Initialize(/* … */);
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    protected override void InitializeListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.ContentList.SiteEditContentListViewBase.InitializeListView);

    B5:
        UnresolvedCall();
    }

    private bool IsFiltered()
    {
        // cmp w8, #7
        return Result();
    }

    private bool IsValidFilter(MysekaiMusicRecordModel recordModel)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicUtility.GetMusicTagByUnitType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMusicTags(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    public override void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B11;
        if ((w19 & (1UL << 31)) != 0) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B12;
        // cmp w8, w19
        if (ArmCondition.LE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentRecordList.SetupCell(/* … */);
        if (x0 == 0) goto B12;
        UIPartsItemThumbnail.SetSeName(/* … */);
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnFiltered(UnitType unitType)
    {
        if (x0 == 0) goto B2;
        // cmp w1, #7
        UIPartsFilterButton.set_Filter(/* … */);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        return;
    }

    private void OnSelectRecord(MysekaiMusicRecordModel recordModel, int index)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private void RefreshFilterButton()
    {
        if (x0 == 0) goto B2;
        // cmp w8, #7
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B2:
        UnresolvedCall();
    }

    private void SetupCell(UIPartsItemThumbnailListViewItem cell, MysekaiMusicRecordModel recordModel)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem.Setup);

    B5:
        UnresolvedCall();
    }

    private void ShowFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.UnitFilterDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private IEnumerable<MysekaiMusicRecordModel> SortCellDataList(IEnumerable<MysekaiMusicRecordModel> sortList, SortType sortType, SortOrderBy sortOrder)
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
        // cmp w22, #4
        if (ArmCondition.EQ) goto B7;
        // cmp w22, #2
        if (ArmCondition.EQ) goto B8;
        if (w22 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w19 != 0) goto B10;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B9;

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B9:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w19 == 0) goto B6;

    B10:
        TailCall(System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateCellDataList(SortType sortType, SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentRecordList.CreateCellDataList(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentRecordList.GetFilteredCellDataList(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentRecordList.SortCellDataList(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.ListView.CreateViewItem(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B14;
        UI.ListView.SetContentPosition(/* … */);
        TailCall(Sekai.Mysekai.ContentList.SiteEditContentListViewBase.SetNothingMessage);

    B14:
        UnresolvedCall();
    }

    public override void UpdateView()
    {
        if (x0 == 0) goto B4;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B4;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentRecordList.UpdateCellDataList(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #7
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B4:
        UnresolvedCall();
    }

}
