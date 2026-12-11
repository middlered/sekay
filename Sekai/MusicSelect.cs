// Sekai.MusicSelect
namespace Sekai;

class MusicSelect
{
    public MusicSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateCheckListFromCurrentList(int listIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B6;

    B3:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B7;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B7:
        TailCall(Unresolved);
    }

    private void CreateMusicList(MusicViewDataBase[] musics)
    {
        // Generated implementations: 1, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public void Initialize(MusicListViewMode musicListViewMode, Action<MusicViewDataBase> onSelectMusic)
    {
        TailCall(Unresolved);
    }

    protected void ListMovedCenterUnchanged()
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

    protected void ListViewOnChangeCenterCell(ListViewItem item)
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

    protected virtual void ListViewOnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B11;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B20;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (x23 == 0) goto B21;
        if (x0 == 0) goto B26;
        _ = MasterMusicAllModel.Id;

    B26:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B11;
        if (x8 != 0) goto B22;

    B11:
        UnresolvedCall();

    B20:

    B21:
        if (x8 == 0) goto B11;

    B22:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    protected void ListViewOnExecuteSnapEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        // cmp w8, #2
        if (ArmCondition.NE) goto B23;
        goto B24;

    B23:
        CallIndirect(x9);

    B24:
        if (x8 == 0) goto B14;
        CP.MathUtility.Wrap(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B13;
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        if (x8 == 0) goto B14;
        UnresolvedCall();

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected virtual void ListViewOnInstantiate(ListViewItem item)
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

    private void OnCheckMusicCell(bool isCheck, int index)
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<MusicSelect.<>c__DisplayClass64_0>(/* … */);
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B21;
        // cmp w9, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        goto B16;

    B11:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B16:
        if (w8 != 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        UI.ListView.OnExcuteAllCell(/* … */);

    B19:
        if (x8 == 0) goto B22;
        CallIndirect(x9);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private void OnClickChangeMusicList(MusicListViewMode viewMode)
    {
        TailCall(Sekai.MusicSelect.SwitchListViewMode);
    }

    private void OnSelectCell(MusicViewDataBase data)
    {
        if (x1 == 0) goto B5;
        if (x9 == 0) goto B3;
        CallIndirect(x10);

    B3:
        if (x8 == 0) goto B6;
        TailCall(Unresolved);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void RefreshJackets()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.MusicSelectGridView.RefreshJackets);

    B5:
        UnresolvedCall();
    }

    public void ResetScrollVelocity()
    {
        if (w8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.MusicSelectGridView.ResetScrollVelocity);

    B31:
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x19 == 0) goto B10;

    B36:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetActiveGridView(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetActiveListView(bool active)
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void SetMusicCustomScoreDataDic(Dictionary<int, MusicSelectMusicCustomScoreData> musicCustomScoreDataDic)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void SetMysekaiSettingBGM()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(Sekai.MusicSelectListView.SetMysekaiSettingBGM);

    B4:
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.MusicSelectGridView.SetMysekaiSettingBGM);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetUserInteractable(bool isInteractable)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B29;
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B6:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.MusicSelectGridView.SetUserInteractable);

    B29:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(MusicViewDataBase[] musics, MusicDifficulty difficulty, MusicPlayType playType, LiveType liveType, MusicViewDataBase selectedMusic, MusicSelect.CellViewMode cellViewMode = (MusicSelect.CellViewMode)0, bool isOpenTournament = false)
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
        MusicSelect.CreateMusicList(/* … */);
        if (x1 == 0) goto B5;
        if (x8 != 0) goto B6;
        goto B16;

    B5:
        if (x8 == 0) goto B16;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UI.MusicSelectChangeViewButton.Setup(/* … */);
        MusicSelect.SwitchListViewMode(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    private void SetupGridView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        UI.MusicSelectGridView.Setup(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void SetupListView()
    {
        // Generated implementations: 2, 176 bytes total.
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
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Unresolved);

    B38:
        UnresolvedCall();
        CallConstructor<MusicSelect.<>c__DisplayClass53_0>(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B27;
        if (x8 == 0) goto B14;
        // cmp x10, x9
        // cmp x10, x9
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B11:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x8 != 0) goto B20;
        goto B27;

    B14:
        UnresolvedCall();
        if (x8 != 0) goto B11;

    B15:
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x8 != 0) goto B20;
        goto B27;

    B19:
        if (x8 == 0) goto B27;

    B20:
        if (x0 == 0) goto B27;
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B27;
        UI.ListView.SetContentFirstIndex(/* … */);
        if (x19 == 0) goto B27;
        // cmp w8, #2
        if (ArmCondition.NE) goto B42;
        goto B43;

    B42:
        CallIndirect(x9);

    B43:
        MusicSelectListView.StartHighlightListViewItem(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public UniTask Shuffle<T>(T picked, float power, CancellationToken ct)
    {
        if (x8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SwitchListViewMode(MusicListViewMode mode)
    {
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        // cmp w19, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        // cmp w19, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        // cmp w19, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w19 == 0) goto B9;
        // cmp w19, #1
        if (ArmCondition.NE) goto B8;
        MusicSelect.SetupGridView(/* … */);

    B8:
        return;

    B9:
        MusicSelect.SetupListView(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateCell(ListViewItem viewItem, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w10, w9
        if (ArmCondition.LO) goto B10;
        // cmp x8, x1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UI.MusicSelectListCellNeutralContents.UpdateViewData(/* … */);
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void UpdateCellViewMode(MusicSelect.CellViewMode cellViewMode)
    {
        return;
    }

    public void UpdateCells()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B4:
        UnresolvedCall();
    }

    public void UpdateDifficulty(MusicDifficulty difficulty)
    {
        if (w8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.MusicSelectGridView.UpdateMusicDifficulty);

    B9:
        TailCall(Sekai.MusicSelect.SetupListView);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void UpdateMusicDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B10;
        UI.MusicSelectGridView.UpdateMusicDataList(/* … */);
        goto B7;

    B6:
        MusicSelect.SetupListView(/* … */);

    B7:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void UpdateMusicDataList(MusicViewDataBase[] musicList, MusicDifficulty difficulty, MusicViewDataBase selectedMusic)
    {
        if (x3 == 0) goto B3;
        if (x8 == 0) goto B4;

    B6:
        UnresolvedCall();
        MusicSelect.CreateMusicList(/* … */);
        TailCall(Sekai.MusicSelect.UpdateMusicDataList);

    B3:
        if (x8 != 0) goto B6;

    B4:
        UnresolvedCall();
    }

    private void UpdateSelectedMusicData(MusicViewDataBase data)
    {
        if (x1 == 0) goto B3;
        if (x8 == 0) goto B7;

    B6:
        TailCall(Unresolved);

    B3:
        if (x8 != 0) goto B6;

    B7:
        UnresolvedCall();
    }

    public void UpdateTournamentBadgeActive()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(Sekai.MusicSelectListView.UpdateTournamentBadgeActive);

    B4:
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.MusicSelectGridView.UpdateTournamentBadgeActive);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public static string get_AnotherVocalShopTransitionDescription()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.WordingManager.Get);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);
    }

    public List<int> get_CheckedMusicData()
    {
        return Result();
    }

    public bool get_ExistsReleasedMusic()
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    public List<MusicViewDataBase> get_MusicDataList()
    {
        return Result();
    }

    public MusicListViewMode get_MusicSelectViewMode()
    {
        return Result();
    }

    public Action<bool, MusicViewDataBase> get_OnCheckMusic()
    {
        return Result();
    }

    public MusicViewDataBase get_SelectedMusicData()
    {
        return Result();
    }

    public int get_SelectedMusicId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    private Action<MusicViewDataBase> get__onSelectMusic()
    {
        return Result();
    }

    public void set_OnCheckMusic(Action<bool, MusicViewDataBase> value)
    {
        TailCall(Unresolved);
    }

    private void set__onSelectMusic(Action<MusicViewDataBase> value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 2.
}
