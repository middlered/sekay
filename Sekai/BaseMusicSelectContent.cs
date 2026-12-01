// Sekai.BaseMusicSelectContent
namespace Sekai;

class BaseMusicSelectContent
{
    protected BaseMusicSelectContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void ClearContentView()
    {
        if (x0 == 0) goto B4;
        UI.ListView.Clear(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected virtual void CreateItemDataList(CategoryTabType tabType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterMusicAllMap);

    B4:
        UnresolvedCall();
    }

    public void ExitStart()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.StopSnap);

    B5:
        UnresolvedCall();
    }

    protected virtual void InitializeSelectMusicId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B5;
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    protected void OnChangeCenterCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x21 == 0) goto B12;
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B12;
        CallIndirect(x9);
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    protected void OnExecuteSnapEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.NE) goto B20;
        goto B21;

    B20:
        CallIndirect(x9);

    B21:
        if (x8 == 0) goto B12;
        CP.MathUtility.Wrap(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected virtual void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    protected void OnListMovedCenterUnchanged()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    protected void OnLoadJacketAllCell(ListViewItem listViewItem, int listViewIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;
        return;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    protected void PlayBgm(MusicItemData data)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    protected void SetCellData()
    {
        // Generated implementations: 1, 36 bytes total.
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
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Max(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.ListView.CreateViewItem(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x0 == 0) goto B11;
        UI.ListView.SetContentFirstIndex(/* … */);
        if (x19 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B22;
        goto B23;

    B22:
        CallIndirect(x9);

    B23:
        MusicSelectListView.StartHighlightListViewItem(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public virtual void Setup(CategoryTabType tabType)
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
        if ((w20 & (1UL << 0)) == 0) goto B16;
        return;

    B16:
        TailCall(Sekai.BaseMusicSelectContent.SetCellData);

    B17:
        UnresolvedCall();
    }

    protected virtual void SortMusicItemList()
    {
        return;
    }

    protected void UpdateBackgroundJacket(MusicItemData data)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    protected virtual void UpdateSelectedDataDisplay(MusicItemData data)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void UpdateView(CategoryTabType tabType)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x8 != 0) goto B13;
        goto B17;

    B12:
        if (x8 == 0) goto B17;

    B13:
        if (x0 == 0) goto B17;
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B17;
        UI.ListView.SetContentFirstIndex(/* … */);
        if (x19 == 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.NE) goto B28;
        goto B29;

    B28:
        CallIndirect(x9);

    B29:
        MusicSelectListView.StartHighlightListViewItem(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public MusicItemData get_SelectItem()
    {
        return Result();
    }

    protected Dictionary<int, MusicViewDataBase> get__allMusicViewDataBases()
    {
        if (x21 == 0) goto B2;
        return Result();

    B2:
        CallIndirect(x9);
        UnresolvedCall();
        return Result();
    }

    public void set_SelectItem(MusicItemData value)
    {
        TailCall(Unresolved);
    }

}
