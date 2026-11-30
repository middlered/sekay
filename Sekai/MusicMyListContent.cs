// Sekai.MusicMyListContent
namespace Sekai;

class MusicMyListContent
{
    public MusicMyListContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override Dictionary<int, MusicViewDataBase> CreateAllMusicViewDataBases()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MusicViewDataCache.WaitForCacheComplete(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MusicViewDataCache.UpdateTypes(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        return Result();

    B13:
        UnresolvedCall();
    }

    protected override void CreateItemDataList(CategoryTabType tabType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMusicAllMap(/* … */);
        if (x23 != 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicUtility.CreateMyListCellDataList(/* … */);
        UnresolvedCall();
        if (x23 != 0) goto B15;
        CallIndirect(x9);
        UnresolvedCall();

    B15:
        MusicUtility.GetMusicIds(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        // cmp w19, #0
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B9;
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

    private void Decide(MusicItemData data)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private LiveType GetLiveType()
    {
        return Result();
    }

    protected override void InitializeSelectMusicId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<MyListLastSelectConfig>(/* … */);
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B6;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnCreateCell(ListViewItem item, int listIndex)
    {
        return;
    }

    protected override void OnInstantiate(ListViewItem item)
    {
        return;
    }

    public void SetSortFilterType(MusicSelectSortFilterData sortFilterData)
    {
        if (x1 == 0) goto B10;
        _ = MusicSelectSortFilterData.ClearFilterType;
        _ = MusicSelectSortFilterData.MusicFilterType;
        _ = MusicSelectSortFilterData.UnCheckedFilterMVTypes;
        UnresolvedCall();
        _ = MusicSelectSortFilterData.SortType;

    B10:
        return;
    }

    protected override void SortMusicItemList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.MusicUtility.SortMusicItemDataList);
    }

    protected override void UpdateHighlightedCellData(CategoryTabType tabType)
    {
        // Generated implementations: 3, 144 bytes total.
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

    B2:
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x1 == 0) goto B6;
        goto B24;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterMusicAllMap(/* … */);
        if (x23 == 0) goto B33;
        if (x8 == 0) goto B26;

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B9:
        if (w8 == 0) goto B28;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        MusicUtility.CreateMyListCellDataList(/* … */);
        MusicUtility.SortMusicItemDataList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);

    B16:
        if (x8 == 0) goto B30;
        // cmp w21, w8
        if (ArmCondition.GE) goto B23;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B16;
        goto B24;

    B23:

    B24:
        UnresolvedCall();

    B25:
        return;

    B33:
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 != 0) goto B8;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B30:
        UnresolvedCall();
    }

    protected override void UpdateSelectedDataDisplay(MusicItemData data)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public MusicSelectClearFilterType get_ClearFilterType()
    {
        return Result();
    }

    public MusicDifficulty get_Difficulty()
    {
        return Result();
    }

    public MusicSelectMusicFilterType get_MusicFilterType()
    {
        return Result();
    }

    public MusicSelectSortType get_SortType()
    {
        return Result();
    }

    public MusicSelectMVFilterType[] get_UnCheckedFilterMVTypes()
    {
        return Result();
    }

    public void set_ClearFilterType(MusicSelectClearFilterType value)
    {
        return;
    }

    public void set_Difficulty(MusicDifficulty value)
    {
        return;
    }

    public void set_MusicFilterType(MusicSelectMusicFilterType value)
    {
        return;
    }

    public void set_SortType(MusicSelectSortType value)
    {
        return;
    }

    public void set_UnCheckedFilterMVTypes(MusicSelectMVFilterType[] value)
    {
        TailCall(Unresolved);
    }

}
