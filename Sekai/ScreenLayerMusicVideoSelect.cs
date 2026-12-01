// Sekai.ScreenLayerMusicVideoSelect
namespace Sekai;

class ScreenLayerMusicVideoSelect
{
    public ScreenLayerMusicVideoSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private bool CheckChangedDefaultMusic()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        _ = ApplicationLocalSettings.DefaultMusicType;
        // cmp w19, w0
        return Result();

    B2:
        UnresolvedCall();
    }

    private Dictionary<int, MusicViewDataBase> CreateAllMusicViewDataBases()
    {
        // Generated implementations: 3, 632 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B38:
        if (x8 != 0) goto B6;
        goto B36;

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B40:
        UnresolvedCall();
        if (x8 == 0) goto B36;

    B6:
        if (x0 == 0) goto B36;
        MusicViewDataCache.WaitForCacheComplete(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        MusicViewDataCache.UpdateTypes(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (w8 == 0) goto B44;
        if (x1 != 0) goto B46;
        goto B19;

    B44:
        UnresolvedCall();
        if (x1 != 0) goto B46;

    B19:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B46:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        if (x20 == 0) goto B28;

    B24:
        if (w8 == 0) goto B48;

    B47:
        if (x2 != 0) goto B50;
        goto B32;

    B27:
        UnresolvedCall();
        if (x20 != 0) goto B24;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B48:
        UnresolvedCall();
        if (x2 != 0) goto B50;

    B32:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        TailCall(System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B36:
        UnresolvedCall();
    }

    private void CreateData()
    {
        CallIndirect(x9);
        if (x20 != 0) goto B5;
        ScreenLayerMusicVideoSelect.CreateAllMusicViewDataBases(/* … */);
        UnresolvedCall();

    B5:
        ScreenLayerMusicVideoSelect.GetFilteredCellDataList(/* … */);
        ScreenLayerMusicVideoSelect.SortDisplayDataList(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerMusicVideoSelect.CreateSelectMusicCellData);
    }

    private MusicViewDataBase[] CreateDisplayMusicData()
    {
        if (x20 != 0) goto B5;
        ScreenLayerMusicVideoSelect.CreateAllMusicViewDataBases(/* … */);
        UnresolvedCall();

    B5:
        ScreenLayerMusicVideoSelect.GetFilteredCellDataList(/* … */);
        TailCall(Sekai.ScreenLayerMusicVideoSelect.SortDisplayDataList);
    }

    protected virtual CategoryTabType[] CreateFilteringTabDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicUtility.MyListIndexToCategoryType(/* … */);
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B4;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();
        goto B4;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private void CreateSelectMusicCellData()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        // cmp w8, #0
        if (ArmCondition.LE) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<MusicViewDataBase>(/* … */);
        UnresolvedCall();
        return;

    B6:
        TailCall(Unresolved);

    B7:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    protected virtual void CreateTabData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        UnresolvedCall();
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        MusicSelectUnitTabList.Initialize(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    protected bool ExistsMusicDisplayCellData()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    protected MusicViewDataBase[] GetFilteredCellDataList(Dictionary<int, MusicViewDataBase> allMusicViewDataBases, MusicSelectMVFilterType[] unCheckedFilterMVTypes, CategoryTabType categoryTabType)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicUtility.GetMusicVideoIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B8;

    B28:
        UnresolvedCall();

    B7:
        // cmp x26, x8
        if (ArmCondition.GE) goto B25;

    B8:
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        _ = FreeWordFilterContent.IsFiltered;
        if (w0 == 0) goto B18;
        if (x23 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = FreeWordFilterContent.FreeWord;
        if (x24 == 0) goto B27;
        MasterMusicAllModel.ContainsWord(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B29;

    B18:
        if (x23 == 0) goto B27;

    B29:
        if (w9 == 0) goto B31;
        MusicUtility.IsTargetMVFilterType(/* … */);
        if (w0 == 0) goto B7;
        goto B32;

    B31:
        UnresolvedCall();
        MusicUtility.IsTargetMVFilterType(/* … */);
        if (w0 == 0) goto B7;

    B32:
        if (x21 != 0) goto B28;
        goto B27;

    B25:
        if (x21 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B27:
        UnresolvedCall();
    }

    protected MusicSelect.CellViewMode GetMusicSelectCellViewMode()
    {
        return Result();
    }

    protected MenuScreenType GetNextUIForward()
    {
        return Result();
    }

    private bool IsNextMyList()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x102
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private bool IsNextUIForward()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x62
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void LoadSettingFromSaveData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        _ = ApplicationLocalSettings.DefaultMusicType;
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        return;

    B7:
        if (x8 == 0) goto B9;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnApplyOption()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        _ = ApplicationLocalSettings.DefaultMusicType;
        // cmp w20, w0
        if (ArmCondition.NE) goto B3;
        return;

    B3:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (x0 == 0) goto B7;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B7;
        MusicSelect.Setup(/* … */);
        ScreenLayerMusicVideoSelect.UpdateCellPhoneView(/* … */);
        TailCall(Sekai.ScreenLayerMusicVideoSelect.UpdateFilterIcon);

    B7:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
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
        if (x20 == 0) goto B6;
        // cmp w10, w9
        if (ArmCondition.LO) goto B25;
        // cmp x8, x1
        if (ArmCondition.NE) goto B25;
        if (w8 == 0) goto B21;

    B6:
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x8 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B24;
        ScreenLayerMusicVideoSelect.LoadSettingFromSaveData(/* … */);
        ScreenLayerMusicVideoSelect.CreateAllMusicViewDataBases(/* … */);
        UnresolvedCall();
        if (x1 != 0) goto B30;
        ScreenLayerMusicVideoSelect.CreateAllMusicViewDataBases(/* … */);
        UnresolvedCall();

    B30:
        UnresolvedCall();
        ScreenLayerMusicVideoSelect.CreateData(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        MusicSelect.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        ScreenLayerMusicVideoSelect.UpdateFilterIcon(/* … */);
        CallIndirect(x9);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B21:
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        goto B7;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    private void OnChangeSort(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.PlaySEOneShot(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        ApplicationLocalSettings.SaveToStorage(/* … */);
        TailCall(Sekai.ScreenLayerMusicVideoSelect.UpdateMusicListView);

    B5:
        UnresolvedCall();
    }

    private void OnChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = ChangeVocalSubWindowDialog.SelectVocalId;
        if (x20 == 0) goto B13;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B13;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B13;
        MusicSettingDataList.SaveToStorage(/* … */);
        if (x0 == 0) goto B13;
        MusicSelect.Setup(/* … */);
        ScreenLayerMusicVideoSelect.UpdateCellPhoneView(/* … */);
        ScreenLayerMusicVideoSelect.UpdateFilterIcon(/* … */);
        if (x0 == 0) goto B13;
        if (w8 != 0) goto B12;
        MusicSelect.UpdateCells(/* … */);

    B12:
        TailCall(Sekai.ScreenLayerMusicVideoSelect.PlayBgm);

    B13:
        UnresolvedCall();
    }

    public void OnClickCellPhoneChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B9;
        TailCall(Sekai.ChangeVocalSubWindowDialog.Setup);

    B9:
        UnresolvedCall();
    }

    public void OnClickCellPhoneDecide()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<MusicItemData>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        return;

    B10:
        UnresolvedCall();
    }

    protected void OnClickFilter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.MusicVideoFilterDialog.Setup);

    B11:
        UnresolvedCall();
    }

    protected void OnClickMVFilterCancel()
    {
        return;
    }

    protected void OnClickMVFilterOK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        MusicVideoFilterDialog.GetUnCheckedMVTypes(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        ApplicationLocalSettings.SaveToStorage(/* … */);
        ScreenLayerMusicVideoSelect.UpdateMusicListView(/* … */);
        TailCall(Sekai.ScreenLayerMusicVideoSelect.UpdateFilterIcon);

    B9:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B47;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;

    B8:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x62
        if (ArmCondition.EQ) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B15;
        goto B47;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;

    B15:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x102
        if (ArmCondition.EQ) goto B20;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.RemoveScreen(/* … */);

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x62
        if (ArmCondition.EQ) goto B49;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B47;
        ScreenLayerHeader.set_EnableButton(/* … */);

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x20 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B38;
        // cmp x9, x1
        if (ArmCondition.NE) goto B48;
        // cmp x9, x1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        if (w8 == 0) goto B39;

    B36:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B40;
        goto B47;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B39:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;

    B40:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x62
        if (ArmCondition.EQ) goto B46;
        if (w9 == 0) goto B53;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;

    B43:
        if (x0 == 0) goto B47;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B43;

    B46:
        return;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        ScreenLayerMusicVideoSelect.SaveSelectedConfig(/* … */);
        if (x0 == 0) goto B2;
        FreeWordFilterContent.Clear(/* … */);
        TailCall(Sekai.ScreenLayer.OnExited);

    B2:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B18:
        if (x20 != 0) goto B6;
        goto B16;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B20:
        UnresolvedCall();
        if (x20 == 0) goto B16;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        ScreenLayerMusicVideoSelect.SetupCellPhone(/* … */);
        if (x0 == 0) goto B16;
        MusicSelect.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    protected virtual void OnSelectCellCategoryTabList(CategoryTabType tabType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x8 == 0) goto B9;
        if (w9 == 0) goto B10;

    B6:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        ScreenLayerMusicVideoSelect.UpdateMusicListView(/* … */);
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void OnSelectMusic(MusicViewDataBase musicData)
    {
        UnresolvedCall();
        ScreenLayerMusicVideoSelect.UpdateCellPhoneView(/* … */);
        TailCall(Sekai.ScreenLayerMusicVideoSelect.PlayBgm);
    }

    private void OnUpdateFilterSetting()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        UnresolvedCall();
        ApplicationLocalSettings.SaveToStorage(/* … */);
        ScreenLayerMusicVideoSelect.UpdateMusicListView(/* … */);
        TailCall(Sekai.ScreenLayerMusicVideoSelect.UpdateFilterIcon);

    B2:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B7;
        goto B14;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B7:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x62
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x20 == 0) goto B14;
        OutGameBGMController.GetCurrentBGMAssetBundleName(/* … */);
        OutGameBGMController.UnloadAll(/* … */);
        goto B13;

    B12:
        ScreenLayerMusicVideoSelect.UnloadMusicAssetBundleAll(/* … */);

    B13:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B14:
        UnresolvedCall();
    }

    private void PlayBgm(MusicViewDataBase viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B9;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Sekai.OutGameBGMController.LoadAndPlayAsync);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SaveSelectedConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = MusicSelect.SelectedMusicId;
        if (x21 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    protected void SaveSortFilterConfig()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    protected virtual void SetSortOptions()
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

    B2:
        if (x0 == 0) goto B13;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B13;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B13;
        TMPro.TMP_Dropdown.set_value(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B13:
        UnresolvedCall();
    }

    private void SetupCellPhone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B12;
        _ = MasterMusicVocalModel.Id;
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        CallConstructor<ScreenLayerMusicVideoCellPhone.MusicSelectData>(/* … */);
        if (x0 == 0) goto B12;
        ScreenLayerMusicVideoCellPhone.SetupMusicSelect(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    private void SetupFilterContent()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if (x8 == 0) goto B2;
        MusicSelect.Setup(/* … */);
        ScreenLayerMusicVideoSelect.UpdateCellPhoneView(/* … */);
        TailCall(Sekai.ScreenLayerMusicVideoSelect.UpdateFilterIcon);

    B2:
        UnresolvedCall();
    }

    protected MusicViewDataBase[] SortDisplayDataList(MusicViewDataBase[] cellDatas, MusicVideoSortKey musicSelectSortType)
    {
        // Generated implementations: 9, 340 bytes total.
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

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B8;
        if (w20 != 0) goto B72;
        if (w8 == 0) goto B28;
        if (x20 != 0) goto B32;
        goto B29;

    B8:
        if (w8 == 0) goto B14;
        if (x20 != 0) goto B18;
        goto B15;

    B11:
        if (w8 == 0) goto B79;
        if (x20 != 0) goto B25;
        goto B80;

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x20 != 0) goto B73;
        goto B22;

    B21:
        UnresolvedCall();
        if (x20 != 0) goto B73;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B73:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B76;
        if (x20 != 0) goto B93;
        goto B77;

    B76:
        UnresolvedCall();
        if (x20 != 0) goto B93;

    B77:
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B69;

    B79:
        UnresolvedCall();
        if (x20 != 0) goto B25;

    B80:
        if (w9 != 0) goto B82;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B83;
        if (x20 != 0) goto B87;
        goto B84;

    B83:
        UnresolvedCall();
        if (x20 != 0) goto B87;

    B84:
        if (w9 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B90;
        if (x20 != 0) goto B93;
        goto B91;

    B90:
        UnresolvedCall();
        if (x20 != 0) goto B93;

    B91:
        if (w9 != 0) goto B68;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B69:
        UnresolvedCall();

    B93:
        goto B71;

    B28:
        UnresolvedCall();
        if (x20 != 0) goto B32;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B35;
        if (x20 != 0) goto B39;
        goto B36;

    B35:
        UnresolvedCall();
        if (x20 != 0) goto B39;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B42;
        if (x20 != 0) goto B94;
        goto B43;

    B42:
        UnresolvedCall();
        if (x20 != 0) goto B94;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B94:

    B71:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B72:
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    private void UnloadMusicAssetBundleAll()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetAreaBGMName(/* … */);
        if (x19 != 0) goto B11;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetAreaBGMName(/* … */);
        if (x19 == 0) goto B10;

    B11:
        OutGameBGMController.UnloadAll(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B10;
        TailCall(Sekai.OutGameController.PlayBgm);

    B10:
        UnresolvedCall();
    }

    private void UnloadMusicAssetBundles(bool isExcludeSelectCellData)
    {
        if (w1 == 0) goto B3;
        if (x19 == 0) goto B4;
        OutGameBGMController.GetCurrentBGMAssetBundleName(/* … */);
        TailCall(Sekai.OutGameBGMController.UnloadAll);

    B3:
        TailCall(Sekai.ScreenLayerMusicVideoSelect.UnloadMusicAssetBundleAll);

    B4:
        UnresolvedCall();
    }

    private void UnloadMusicAssetBundlesExceptSelected()
    {
        if (x19 == 0) goto B2;
        OutGameBGMController.GetCurrentBGMAssetBundleName(/* … */);
        TailCall(Sekai.OutGameBGMController.UnloadAll);

    B2:
        UnresolvedCall();
    }

    private void UpdateCellPhoneView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B12;
        _ = MasterMusicVocalModel.Id;
        UnresolvedCall();
        CallConstructor<ScreenLayerMusicVideoCellPhone.MusicSelectData>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenLayerMusicVideoCellPhone.SetMusicData);

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenLayerMusicVideoCellPhone.SetupEmpty);

    B12:
        UnresolvedCall();
    }

    private void UpdateFilterIcon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void UpdateHighlightedCellData(bool changeCategory = false)
    {
        // Generated implementations: 2, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B29;
        if (x1 != 0) goto B29;
        if (x0 == 0) goto B34;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        ScreenLayerMusicVideoSelect.SortDisplayDataList(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.FindIndex<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B30;
        if (x21 == 0) goto B34;
        // cmp w25, w8
        if (ArmCondition.GE) goto B31;
        goto B40;

    B28:
        TailCall(Unresolved);

    B38:

    B39:
        // cmp w25, w8
        if (ArmCondition.GE) goto B32;

    B40:
        // cmp w25, w8
        if (ArmCondition.HS) goto B44;
        if (x26 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B34;
        goto B18;

    B17:
        if (x8 == 0) goto B34;

    B18:
        // cmp w9, w10
        if (ArmCondition.GE) goto B39;
        if (x28 == 0) goto B34;
        if (x9 == 0) goto B17;
        if (x9 == 0) goto B17;
        if (x0 == 0) goto B34;
        _ = MasterMusicAllModel.Id;
        if (x0 == 0) goto B34;
        _ = MasterMusicAllModel.Id;
        // cmp w23, w0
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B34;
        // cmp w9, w10
        if (ArmCondition.LO) goto B38;

    B44:
        UnresolvedCall();

    B29:
        goto B33;

    B30:
        goto B33;

    B31:

    B32:

    B33:
        UnresolvedCall();
        return;

    B34:
        UnresolvedCall();
    }

    private void UpdateMusicListView(bool changeCategory = false)
    {
        if (x21 != 0) goto B2;
        ScreenLayerMusicVideoSelect.CreateAllMusicViewDataBases(/* … */);
        UnresolvedCall();

    B2:
        ScreenLayerMusicVideoSelect.GetFilteredCellDataList(/* … */);
        ScreenLayerMusicVideoSelect.SortDisplayDataList(/* … */);
        UnresolvedCall();
        ScreenLayerMusicVideoSelect.UpdateHighlightedCellData(/* … */);
        if (x0 == 0) goto B4;
        MusicSelect.UpdateMusicDataList(/* … */);
        TailCall(Sekai.ScreenLayerMusicVideoSelect.UpdateCellPhoneView);

    B4:
        UnresolvedCall();
    }

    private Dictionary<int, MusicViewDataBase> get_AllMusicViewDataBases()
    {
        if (x0 == 0) goto B5;
        return Result();

    B5:
        ScreenLayerMusicVideoSelect.CreateAllMusicViewDataBases(/* … */);
        UnresolvedCall();
        return Result();
    }

}
