// Sekai.ScreenLayerMusicVideoSelect
namespace Sekai;

class ScreenLayerMusicVideoSelect
{
    public ScreenLayerMusicVideoSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ApplyAutoSwitchedVocal(MusicItemData itemData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = MasterMusicVocalModel.Id;
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, w22
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B17;
        goto B15;

    B12:
        MusicSettingDataList.SaveToStorage(/* … */);
        if (x20 == 0) goto B17;
        MusicItemData.ChangeMusicVocal(/* … */);
        MusicItemData.UpdateVocalName(/* … */);
        if (x0 == 0) goto B17;

    B15:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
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
        // Generated implementations: 3, 656 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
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

    private bool IsWatchableMvVocal(MasterMusicVocalModel vocal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x19 == 0) goto B7;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.MusicUtility.HasAnyWatchableMv);

    B7:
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
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B35;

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

    B35:
        UnresolvedCall();
        CallConstructor<ScreenLayerMusicVideoCellPhone.BootArg>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        goto B7;

    B24:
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
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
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
        ScreenLayerMusicVideoSelect.ApplyAutoSwitchedVocal(/* … */);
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
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        ScreenLayerMusicVideoSelect.SwitchToWatchableVocalIfNeeded(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B12;
        _ = MasterMusicVocalModel.Id;
        goto B14;

    B5:

    B14:
        UnresolvedCall();
        CallConstructor<ScreenLayerMusicVideoCellPhone.MusicSelectData>(/* … */);
        if (x0 == 0) goto B12;
        ScreenLayerMusicVideoCellPhone.SetupMusicSelect(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        ScreenLayerMusicVideoCellPhone.set_OnClickDecide(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.ScreenLayerMusicVideoCellPhone.set_OnClickChangeVocal);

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
        // Generated implementations: 9, 1756 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B97;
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

    B97:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B154;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B154;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B113;
        goto B102;

    B101:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w25, w8
        if (ArmCondition.GE) goto B113;

    B102:
        if (x24 == 0) goto B154;
        if (x8 == 0) goto B108;
        MusicViewDataBase.IsReleased(/* … */);
        if (w0 == 0) goto B110;
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        MusicUtility.RequiresAnotherVocalPurchaseForMv(/* … */);
        goto B111;

    B108:
        if (x23 == 0) goto B154;
        goto B101;

    B110:

    B111:
        if (x23 == 0) goto B154;
        goto B101;

    B113:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B120;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B118;
        if (w8 != 0) goto B122;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B143;
        if (x1 != 0) goto B147;
        goto B144;

    B118:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B123;
        if (x19 != 0) goto B127;
        goto B124;

    B120:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B134;
        if (x1 != 0) goto B138;
        goto B135;

    B122:
        goto B153;

    B123:
        UnresolvedCall();
        if (x19 != 0) goto B127;

    B124:
        if (w10 != 0) goto B126;
        UnresolvedCall();

    B126:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B127:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B130;
        if (x19 != 0) goto B133;
        goto B131;

    B130:
        UnresolvedCall();
        if (x19 != 0) goto B133;

    B131:
        if (w9 != 0) goto B132;
        UnresolvedCall();

    B132:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B133:
        goto B71;

    B134:
        UnresolvedCall();
        if (x1 != 0) goto B138;

    B135:
        if (w10 != 0) goto B137;
        UnresolvedCall();

    B137:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B138:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B140;
        if (x1 != 0) goto B93;
        goto B141;

    B140:
        UnresolvedCall();
        if (x1 != 0) goto B93;

    B141:
        if (w9 != 0) goto B142;
        UnresolvedCall();

    B142:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B93:
        goto B94;

    B143:
        UnresolvedCall();
        if (x1 != 0) goto B147;

    B144:
        if (w10 != 0) goto B146;
        UnresolvedCall();

    B146:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B147:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B149;
        if (x1 != 0) goto B152;
        goto B150;

    B149:
        UnresolvedCall();
        if (x1 != 0) goto B152;

    B150:
        if (w9 != 0) goto B151;
        UnresolvedCall();

    B151:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B152:

    B94:

    B71:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B153:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B154:
        UnresolvedCall();
    }

    private void SwitchToWatchableVocalIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B15;
        _ = MasterMusicVocalModel.Id;
        if (w8 == 0) goto B7;
        MusicUtility.HasAnyWatchableMv(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        MusicUtility.HasAnyWatchableMv(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        MusicUtility.FindFirstWatchableMvVocalId(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;
        if (x0 == 0) goto B15;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B15:
        UnresolvedCall();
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
        ScreenLayerMusicVideoSelect.SwitchToWatchableVocalIfNeeded(/* … */);
        if (x8 == 0) goto B12;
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
