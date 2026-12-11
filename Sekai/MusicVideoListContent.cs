// Sekai.MusicVideoListContent
namespace Sekai;

class MusicVideoListContent
{
    public MusicVideoListContent()
    {
        TailCall(Sekai.BaseMusicSelectContent..ctor);
    }

    public override void ClearContentView()
    {
        if (x0 == 0) goto B6;
        UI.ListView.Clear(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        if (x8 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override Dictionary<int, MusicViewDataBase> CreateAllMusicViewDataBases()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MusicViewDataCache.WaitForCacheComplete(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MusicViewDataCache.UpdateTypes(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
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
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = BaseMusicSelectContent._allMusicViewDataBases;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        MusicUtility.CreateMusicVideoItemDataList(/* … */);
        TailCall(Unresolved);
    }

    private void Decide(MusicItemData data)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public override void Setup(CategoryTabType tabType)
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
        CallIndirect(x9);
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x22 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B5:
        if (x21 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UI.RepeatListVew.SetActiveDragCellGuideLine(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B20;
        TailJumpIndirect(x2);

    B20:
        TailCall(Sekai.BaseMusicSelectContent.SetCellData);

    B17:
        UnresolvedCall();
    }

    protected override void SortMusicItemList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x1 != 0) goto B39;
        _ = BaseMusicSelectContent._allMusicViewDataBases;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        MusicUtility.CreateMusicVideoItemDataList(/* … */);
        MusicUtility.SortMusicItemDataList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);

    B9:
        if (x8 == 0) goto B20;
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B9;

    B39:

    B17:
        UnresolvedCall();

    B18:
        return;

    B19:
        goto B17;

    B20:
        UnresolvedCall();
    }

    protected override void UpdateSelectedDataDisplay(MusicItemData data)
    {
        BaseMusicSelectContent.PlayBgm(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public MusicVideoFilterKey get_FilterKey()
    {
        return Result();
    }

    public MusicVideoSortKey get_SortKey()
    {
        return Result();
    }

    public void set_FilterKey(MusicVideoFilterKey value)
    {
        return;
    }

    public void set_SortKey(MusicVideoSortKey value)
    {
        return;
    }

}
