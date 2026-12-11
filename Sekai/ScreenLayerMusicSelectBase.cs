// Sekai.ScreenLayerMusicSelectBase
namespace Sekai;

class ScreenLayerMusicSelectBase
{
    protected ScreenLayerMusicSelectBase()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayer>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        ScreenLayer.Awake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.UserDataManager.add_OnUpdateUserMusic);

    B4:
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

    private bool CheckChangedMyList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool CheckChangedVocalId()
    {
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        _ = MasterMusicVocalModel.Id;
        // cmp w19, w0
        return Result();

    B6:
        return Result();
    }

    protected void ClearCategoryTab()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicSelectUnitTabList.Clear);

    B5:
        UnresolvedCall();
    }

    protected void ClearTabDataList()
    {
        TailCall(Unresolved);
    }

    protected virtual void CreateData()
    {
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        TailCall(Sekai.ScreenLayerMusicSelectBase.CreateSelectMusicCellData);
    }

    protected virtual CategoryTabType[] CreateFilteringTabDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        return Result();
    }

    protected virtual void CreateMusicData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (x20 == 0) goto B15;

    B12:
        UnresolvedCall();
        if (x0 != 0) goto B6;
        goto B8;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B15:
        ScreenLayerMusicSelectBase.CreateMusicViewDataBases(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B6:
        _ = MusicSelectSortFilterData.SortType;
        if (x0 == 0) goto B8;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private Dictionary<int, MusicViewDataBase> CreateMusicViewDataBases()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MusicViewDataCache.WaitForCacheComplete(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B13;
        CallIndirect(x9);
        if (x20 == 0) goto B13;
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
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<MusicViewDataBase>(/* … */);
        goto B8;

    B6:
        TailCall(Unresolved);

    B7:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);

    B8:
        UnresolvedCall();
        return;
    }

    protected virtual void CreateTabData()
    {
        // Generated implementations: 2, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        CallIndirect(x9);
        UnresolvedCall();
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B12;

    B4:
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B19;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B8:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B12:
        if (x0 == 0) goto B14;
        MusicSelectUnitTabList.Initialize(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private bool ExistCurrentVocalData()
    {
        if (x8 == 0) goto B2;
        // cmp x8, #0
        return Result();

    B2:
        return Result();
    }

    protected bool ExistsMusicDisplayCellData()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    protected virtual MusicViewDataBase[] GetFilteredCellDataList(Dictionary<int, MusicViewDataBase> allMusicViewDataBases, MusicSelectSortFilterData sortFilterData, CategoryTabType categoryTabType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B48:
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        MusicUtility.GetMusicIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B38;
        if (x20 == 0) goto B63;
        // cmp w8, #1
        if (ArmCondition.LT) goto B64;
        goto B9;

    B53:
        // cmp x27, x8
        if (ArmCondition.GE) goto B64;

    B9:
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B53;
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = MusicSelectSortFilterData.IsFilteredFreeWord;
        if (w0 == 0) goto B55;
        if (x24 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterMusicAllModel.ContainsWord(/* … */);
        if (w0 == 0) goto B53;
        _ = MusicSelectSortFilterData.ClearFilterType;
        goto B18;

    B55:
        _ = MusicSelectSortFilterData.ClearFilterType;
        if (x24 == 0) goto B38;

    B18:
        MusicViewDataBase.IsTargetClearFilterType(/* … */);
        if (w0 == 0) goto B53;
        _ = MusicSelectSortFilterData.UnCheckedFilterMVTypes;
        MusicViewDataBase.IsTargetMVFilterType(/* … */);
        if (w0 == 0) goto B53;
        _ = MusicSelectSortFilterData.MusicFilterType;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B60;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B26;
        // cmp w0, #1
        if (ArmCondition.NE) goto B62;
        if (x0 == 0) goto B38;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B38;
        _ = MasterMusicModel.IsNewlyWrittenMusic;
        if ((w0 & (1UL << 0)) == 0) goto B53;
        goto B62;

    B26:
        if (x0 == 0) goto B38;
        _ = MasterMusicAllModel.ExistsAppend;
        if ((w0 & (1UL << 0)) == 0) goto B53;
        goto B62;

    B60:
        if (x8 == 0) goto B53;
        _ = MusicViewDataBase.MusicId;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B53;

    B62:
        if (x22 == 0) goto B38;
        UnresolvedCall();
        goto B53;

    B63:
        // cmp w8, #1
        if (ArmCondition.LT) goto B64;

    B32:
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 != 0) goto B37;
        // cmp x20, x8
        if (ArmCondition.LT) goto B32;

    B64:
        if (x22 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B37:
        if (x0 != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    protected virtual bool GetIsCustomRoom()
    {
        return Result();
    }

    protected virtual Dictionary<int, MusicSelectMusicCustomScoreData> GetMusicCustomScoreDataDic()
    {
        return Result();
    }

    protected virtual MusicViewDataBase[] GetSortedCellDataList(List<MusicViewDataBase> cellDataList, MusicSelectSortType musicSelectSortType)
    {
        // Generated implementations: 16, 628 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B61;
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

    B61:
        // cmp w21, #1
        if (ArmCondition.LE) goto B71;
        // cmp w21, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w21, #3
        if (ArmCondition.EQ) goto B103;
        // cmp w21, #4
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        if (x1 != 0) goto B56;
        if (w9 != 0) goto B70;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B56;

    B71:
        if (w21 == 0) goto B89;
        // cmp w21, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x1 != 0) goto B79;
        if (w10 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B79:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        if (x1 != 0) goto B85;
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B85:
        goto B100;

    B4:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B42;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        goto B88;

    B103:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x20 != 0) goto B87;
        if (w9 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:

    B88:
        goto B101;

    B89:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B91;
        UnresolvedCall();

    B91:
        if (x1 != 0) goto B95;
        if (w10 != 0) goto B94;
        UnresolvedCall();

    B94:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B95:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        if (x1 != 0) goto B56;
        if (w9 != 0) goto B99;
        UnresolvedCall();

    B99:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:

    B100:

    B101:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B58:
        if (x20 == 0) goto B60;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B60:
        UnresolvedCall();
    }

    protected bool HasSelectableCustomMusicScore(int musicId, MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        MusicSelectMusicCustomScoreData.HasSelectableCustomMusicScore(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    protected bool HasSelectedCustomMusicScore(int musicId, MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        MusicSelectMusicCustomScoreData.HasSelectedCustomMusicScore(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    protected void InitializeCategoryTab(CategoryTabType[] tabTypes, CategoryTabType selectTabType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicSelectUnitTabList.Initialize);

    B5:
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
        CallIndirect(x9);
        // cmp w20, w0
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

    private bool IsTargetClearFilterType(MusicViewDataBase musicViewDataBase, MusicSelectClearFilterType clearFilterType)
    {
        // cmp w2, #2
        if (ArmCondition.GT) goto B16;
        // cmp w2, #1
        if (ArmCondition.EQ) goto B7;
        // cmp w2, #2
        if (ArmCondition.NE) goto B6;
        if (x1 == 0) goto B11;
        MusicViewDataBase.GetClearStatus(/* … */);
        // cmp w0, #3

    B6:
        return Result();

    B16:
        // cmp w2, #3
        if (ArmCondition.EQ) goto B9;
        // cmp w2, #4
        if (ArmCondition.NE) goto B6;
        if (x1 == 0) goto B11;
        MusicViewDataBase.GetClearStatus(/* … */);
        // cmp w0, #4
        return Result();

    B7:
        if (x1 == 0) goto B11;
        MusicViewDataBase.GetClearStatus(/* … */);
        // cmp w0, #1
        return Result();

    B9:
        if (x1 == 0) goto B11;
        return Result();

    B11:
        UnresolvedCall();
    }

    protected virtual void LoadSettingFromSaveData()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        if (x8 == 0) goto B5;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnApplyOption()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B5;
        _ = ApplicationLocalSettings.DefaultMusicType;
        // cmp w20, w0
        if (ArmCondition.NE) goto B3;
        return;

    B3:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B5;
        _ = ApplicationLocalSettings.DefaultMusicType;
        TailCall(Sekai.ScreenLayerMusicSelectBase.SetupView);

    B5:
        UnresolvedCall();
    }

    protected void OnApplyVocal()
    {
        CallIndirect(x9);
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicSelect.UpdateMusicDataList);

    B2:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B16:
        if (x8 != 0) goto B6;
        goto B14;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;

    B10:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        MusicSelect.Initialize(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B14:
        UnresolvedCall();
    }

    protected virtual void OnChangeCenterCellMusicSelectSingleListView(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, w8
        if (ArmCondition.HS) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private void OnChangeSort(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B6;
        MusicSelectSortFilterData.SetSortType(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        ScreenLayerMusicSelectBase.UpdateHighlightedCellData(/* … */);
        if (x0 == 0) goto B6;
        MusicSelect.UpdateMusicDataList(/* … */);
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private void OnChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = ChangeVocalSubWindowDialog.SelectVocalId;
        if (x20 == 0) goto B12;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B12;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B12;
        MusicSettingDataList.SaveToStorage(/* … */);
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B11;
        return;

    B11:
        TailCall(Sekai.MusicSelect.UpdateCells);

    B12:
        UnresolvedCall();
    }

    public void OnClickChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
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
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        // cmp w24, #1
        TailCall(Sekai.ChangeVocalSubWindowDialog.Setup);

    B9:
        UnresolvedCall();
    }

    public virtual void OnClickDecide()
    {
        return;
    }

    protected virtual void OnClickFilter()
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
        TailCall(Sekai.MusicSelectFilterDialog.Setup);

    B11:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.UserDataManager.remove_OnUpdateUserMusic);

    B4:
        UnresolvedCall();
    }

    protected virtual void OnDifficultyUpdating()
    {
        return;
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B27:
        if (x20 != 0) goto B6;
        goto B25;

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B29:
        UnresolvedCall();
        if (x20 == 0) goto B25;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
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
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = MasterMusicVocalModel.Id;

    B30:
        if (w9 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B32:
        if (w9 == 0) goto B36;

    B33:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B18:
        if (x0 == 0) goto B25;
        TailJumpIndirect(x2);

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B21:
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if (w9 != 0) goto B33;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        CallIndirect(x9);
        TailCall(Sekai.ScreenLayer.OnExited);
    }

    protected void OnFilterCancel()
    {
        TailCall(Unresolved);
    }

    protected void OnFilterOK()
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
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MusicSelectSortFilterData.SetFilterType(/* … */);
        UnresolvedCall();
        ScreenLayerMusicSelectBase.OnUpdateFilterSetting(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B31:
        if (x20 != 0) goto B6;
        goto B29;

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B33:
        UnresolvedCall();
        if (x20 == 0) goto B29;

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
        ScreenLayerMusicSelectBase.CreateMusicViewDataBases(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B24;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B29;
        _ = ApplicationLocalSettings.DefaultMusicType;
        // cmp w20, w0
        if (ArmCondition.NE) goto B27;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = MasterMusicVocalModel.Id;
        // cmp w20, w0
        if (ArmCondition.NE) goto B27;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (w0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B27;
        TailJumpIndirect(x2);

    B24:
        CallIndirect(x9);
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B27:
        ScreenLayerMusicSelectBase.SetupView(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        TailCall(Unresolved);

    B29:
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
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B9;

    B6:
        CallIndirect(x9);
        ScreenLayerMusicSelectBase.UpdateHighlightedCellData(/* … */);
        if (x0 == 0) goto B8;
        MusicSelect.UpdateMusicDataList(/* … */);
        CallIndirect(x9);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    protected virtual void OnSelectMusic(MusicViewDataBase data)
    {
        UnresolvedCall();
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    protected void OnSortCancel()
    {
        TailCall(Unresolved);
    }

    private void OnUpdateFilterSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        CallIndirect(x9);
        ScreenLayerMusicSelectBase.UpdateHighlightedCellData(/* … */);
        if (x0 == 0) goto B15;
        MusicSelect.UpdateMusicDataList(/* … */);
        CallIndirect(x9);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B14;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B7:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B9:
        if (x0 == 0) goto B15;
        MusicSelectSortFilterData.IsFiltered(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnUpdateUserMusic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;

    B1:
        return;
    }

    public override void OnWillExit()
    {
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B3:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B4:
        ScreenManager.GetNextUIScreenType(/* … */);
        CallIndirect(x9);
        // cmp w20, w0
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        ScreenLayerMusicSelectBase.UnloadMusicAssetBundlesExceptSelected(/* … */);
        goto B9;

    B8:
        ScreenLayerMusicSelectBase.UnloadMusicAssetBundleAll(/* … */);

    B9:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B4;

    B12:
        UnresolvedCall();
    }

    private void PlayBgm(bool existsSelectCellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x19 == 0) goto B10;
        TailCall(Sekai.OutGameBGMController.LoadAndPlayAsync);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected virtual void SaveSortFilterConfig()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicSelectSortFilterData.Save);

    B5:
        UnresolvedCall();
    }

    protected void SetDifficultyType(MusicDifficulty type)
    {
        return;
    }

    private void SetForceRebuildView()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B14;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B14;
        _ = MusicSelectSortFilterData.SortType;
        if (x20 == 0) goto B14;
        TMPro.TMP_Dropdown.set_value(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B14:
        UnresolvedCall();
    }

    private void SetupFilterContent()
    {
        // Generated implementations: 1, 52 bytes total.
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

    protected void SetupInitialDataFromSetting(CategoryTabType categoryTabType, int musicId, MusicDifficulty musicDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.LT) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x21 == 0) goto B8;
        MasterMusicAllModel.ExistDifficulty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B8;
        MusicSelectMusicCustomScoreData.HasSelectedCustomMusicScore(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        MasterMusicAllModel.GetDefaultDifficulty(/* … */);

    B16:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetupSortFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x20 == 0) goto B21;
        MusicSelect.Setup(/* … */);
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        MusicSelect.UpdateMusicDataList(/* … */);
        if (w9 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B19;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B25:
        if (w9 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B19;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B15:
        if (x0 == 0) goto B21;
        MusicSelectSortFilterData.IsFiltered(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B19:
        if (x0 == 0) goto B21;
        TailCall(Sekai.FreeWordFilterContent.Clear);

    B21:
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
        if (w1 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UnloadMusicAssetBundlesExceptSelected);

    B2:
        TailCall(Sekai.ScreenLayerMusicSelectBase.UnloadMusicAssetBundleAll);
    }

    private void UnloadMusicAssetBundlesExceptSelected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetMusicShortName(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.OutGameBGMController.UnloadAll);

    B5:
        UnresolvedCall();
    }

    public void UpdateDifficulty(MusicDifficulty type, bool forceUpdate = false)
    {
        // cmp w8, w1
        // ccmp w2, #0, #0, eq
        if (ArmCondition.EQ) goto B5;
        CallIndirect(x9);
        CallIndirect(x9);
        ScreenLayerMusicSelectBase.UpdateHighlightedCellData(/* … */);
        if (x0 == 0) goto B6;
        MusicSelect.UpdateMusicDataList(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        MusicSelect.UpdateDifficulty(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;

    B6:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B34;
        if (x1 != 0) goto B34;
        if (x0 == 0) goto B52;
        _ = MusicSelectSortFilterData.SortType;
        // cmp w21, w0
        if (ArmCondition.EQ) goto B10;
        if (x0 == 0) goto B52;
        _ = MusicSelectSortFilterData.SortType;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.FindIndex<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B36;
        if (x8 == 0) goto B52;
        goto B15;

    B13:

    B14:
        if (x8 == 0) goto B52;

    B15:
        // cmp w21, w9
        if (ArmCondition.GE) goto B35;
        if (ArmCondition.HS) goto B53;
        if (x25 == 0) goto B14;
        if (x9 == 0) goto B14;
        if (x9 == 0) goto B52;
        goto B22;

    B21:
        if (x9 == 0) goto B52;

    B22:
        // cmp w8, w10
        if (ArmCondition.GE) goto B13;
        if (x26 == 0) goto B52;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B52;
        _ = MasterMusicAllModel.Id;
        if (x0 == 0) goto B52;
        _ = MasterMusicAllModel.Id;
        // cmp w23, w0
        if (ArmCondition.NE) goto B21;
        if (x9 == 0) goto B52;
        // cmp w8, w10
        if (ArmCondition.HS) goto B53;
        if (x8 == 0) goto B52;
        goto B14;

    B33:
        TailCall(Unresolved);

    B34:
        goto B51;

    B35:
        goto B51;

    B36:
        UnresolvedCall();
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        if (x20 == 0) goto B52;
        if (x0 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B54;

    B41:
        if (w8 == 0) goto B53;
        UnresolvedCall();
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B52;
        _ = MasterMusicModel.Title;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B54;

    B47:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B53;
        UnresolvedCall();
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        CP.LogUtility.LogError(/* … */);

    B51:
        UnresolvedCall();
        return;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual void UpdateMusicDisplayCellData(CategoryTabType categoryTabType, MusicSelectSortFilterData sortFilterData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 != 0) goto B10;
        ScreenLayerMusicSelectBase.CreateMusicViewDataBases(/* … */);
        UnresolvedCall();

    B10:
        CallIndirect(x9);
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B8;
        _ = MusicSelectSortFilterData.SortType;
        CallIndirect(x9);
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected void UpdateMusicListView(CategoryTabType categoryTabType, bool changeCategory = false)
    {
        CallIndirect(x9);
        ScreenLayerMusicSelectBase.UpdateHighlightedCellData(/* … */);
        if (x0 == 0) goto B2;
        MusicSelect.UpdateMusicDataList(/* … */);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    private void UpdateReleaseConditionDisplay(bool existsSelectCellData)
    {
        return;
    }

    protected virtual void UpdateSelectedDataDisplay()
    {
        // cmp x8, #0
        ScreenLayerMusicSelectBase.PlayBgm(/* … */);
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicSelect.UpdateTournamentBadgeActive);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private Dictionary<int, MusicViewDataBase> get_AllMusicViewDataBases()
    {
        if (x0 == 0) goto B5;
        return Result();

    B5:
        ScreenLayerMusicSelectBase.CreateMusicViewDataBases(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected CategoryTabType[] get_CategoryTabCellDataList()
    {
        return Result();
    }

    protected MusicSelectUnitTabList get_CategoryTabList()
    {
        return Result();
    }

    protected bool get_ExistsReleasedMusic()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicSelect.get_ExistsReleasedMusic);

    B5:
        UnresolvedCall();
    }

    protected bool get_ForceRebuildView()
    {
        return Result();
    }

    public MusicSelect get_MusicSelect()
    {
        return Result();
    }

    protected MusicListViewMode get_MusicSelectViewMode()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    protected int get_SelectedMusicId()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicSelect.get_SelectedMusicId);

    B5:
        UnresolvedCall();
    }

    protected void set_ForceRebuildView(bool value)
    {
        return;
    }

}
