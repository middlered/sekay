// Sekai.CharacterArchive.State.AnotherVocalState
namespace Sekai.CharacterArchive.State;

class AnotherVocalState
{
    public AnotherVocalState(ScreenLayerCharacterArchive owner, CharacterArchivePageBase targetPage, Action<bool> setActiveInfoButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.BaseCharacterArchivePageState>(/* … */);
        if (x20 == 0) goto B6;
        // cmp w11, w9
        if (ArmCondition.HS) goto B7;
        // cmp w11, w9
        if (ArmCondition.LO) goto B8;

    B5:
        // cmp x9, x8
        goto B15;

    B6:
        goto B15;

    B7:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B8:

    B15:
        UnresolvedCall();
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    private List<CharacterArchiveAnotherVocalCell.ViewData> CreateShowViewData(CharacterArchiveSortFilterData setting)
    {
        // Generated implementations: 5, 248 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B30;
        if (w10 == 0) goto B40;
        if (w9 == 0) goto B42;
        if (x19 != 0) goto B46;
        goto B43;

    B40:
        if (w9 == 0) goto B47;
        if (x19 != 0) goto B51;
        goto B48;

    B42:
        UnresolvedCall();
        if (x19 != 0) goto B46;

    B43:
        if (w10 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B46:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (x20 == 0) goto B27;
        if (x19 == 0) goto B30;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        return Result();

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B26;

    B30:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        if (x19 != 0) goto B51;

    B48:
        if (w10 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B24;
        goto B23;
    }

    private SortFilterDisplayStatus CreateSortFilterDisplayStatus()
    {
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        if (x0 == 0) goto B2;
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private List<CharacterArchiveAnotherVocalCell.ViewData> CreateViewData()
    {
        // Generated implementations: 2, 436 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterMusicVocalAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B44;
        if (x9 == 0) goto B57;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B57:
        UnresolvedCall();
        goto B58;

    B9:

    B58:
        CallIndirect(x9);

    B11:
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveAnotherVocalCell.ViewData>(/* … */);
        if (x19 == 0) goto B41;
        UnresolvedCall();
        goto B11;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x20 != 0) goto B45;
        return Result();

    B39:
        UnresolvedCall();
        goto B43;

    B40:
        UnresolvedCall();
        goto B43;

    B41:
        UnresolvedCall();
        goto B43;

    B42:
        UnresolvedCall();

    B43:

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;
    }

    private UniTask DisposeAsync()
    {
        // Async MoveNext: 920 bytes, 54 blocks, 21 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CharacterArchive.State.BaseCharacterArchivePageState.DisposeAsset x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 932 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool IsEnabledFilter(CharacterArchiveSortFilterData sortFilterData)
    {
        if (x1 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public override void OnChangeSortDropdown(int selectedIndex)
    {
        return;
    }

    private void OnChangeSortFilter(CharacterArchiveSortFilterData setting)
    {
        TailCall(Sekai.CharacterArchive.State.AnotherVocalState.RefreshAllPage);
    }

    private void OnCloseFilterDialog()
    {
        if (x8 == 0) goto B3;
        CharacterArchive.State.BaseCharacterArchivePageState.SaveLocalData(/* … */);
        CharacterArchive.State.AnotherVocalState.RefreshAllPage(/* … */);
        if (x20 == 0) goto B3;
        // cmp w8, #0
        TailCall(Sekai.CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler);

    B3:
        UnresolvedCall();
    }

    public override void OnEnter()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B7;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        if (x20 == 0) goto B7;
        CharacterArchive.MissionNotice.Setup(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CharacterArchive.MissionNotice.ShowRoutine(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        CharacterArchive.State.AnotherVocalState.CreateViewData(/* … */);
        UnresolvedCall();
        CharacterArchive.State.AnotherVocalState.RefreshAllPage(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnSelectedItem(int pageIndex, int dataIndex)
    {
        // Async MoveNext: 404 bytes, 24 blocks, 8 conditional branches.
        // Async call: Sekai.CharacterArchive.State.AnotherVocalState.ShowAnotherVocalArchiveLockSubWindowDialog x1
        // Async call: Sekai.CharacterArchive.State.AnotherVocalState.ShowAnotherVocalArchiveWindowDialog x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public override void OnSwitchSortOrder(SortOrderBy orderBy)
    {
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        if (x0 == 0) goto B2;
        // cmp w20, #1
        CharacterArchive.State.BaseCharacterArchivePageState.SaveLocalData(/* … */);
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        TailCall(Sekai.CharacterArchive.State.AnotherVocalState.RefreshAllPage);

    B2:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    public override void OpenFilerDialog(Action<SortFilterDisplayStatus> onUpdateSortFilter)
    {
        // Generated implementations: 1, 192 bytes total.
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
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        if (x19 == 0) goto B9;
        TailCall(Sekai.CharacterArchive.CharacterArchiveCommonFilterDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void RefreshAllPage()
    {
        // Generated implementations: 1, 416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        CharacterArchive.State.AnotherVocalState.CreateShowViewData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        // cmp w8, #0
        CharacterArchive.ScreenLayerCharacterArchive.SetActiveNoContentsMessage(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B10;

    B7:
        if (x20 != 0) goto B11;
        goto B18;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        if (x20 == 0) goto B18;

    B11:
        UnresolvedCall();
        if (w0 == 0) goto B14;
        // cmp w2, #1
        if (ArmCondition.LT) goto B15;
        System.Array.Clear(/* … */);
        goto B15;

    B14:

    B15:
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        // fcmp s1, s0
        // cmp w8, #0
        // cmp w8, #2
        TailCall(Sekai.CharacterArchive.PageController.RefreshPage);

    B18:
        UnresolvedCall();
    }

    private void ShowAnotherVocalArchiveLockSubWindowDialog(CharacterArchiveAnotherVocalCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(Sekai.AnotherVocalArchiveLockSubWindowDialog.Setup);

    B11:
        UnresolvedCall();
    }

    private void ShowAnotherVocalArchiveWindowDialog(CharacterArchiveAnotherVocalCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.PlaySE(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (x0 == 0) goto B11;
        // cmp w8, #0
        TailCall(Sekai.AnotherVocalArchiveDialog.Setup);

    B11:
        UnresolvedCall();
    }

    public override SortFilterDisplayStatus get_CurrentSortFilterDisplayStatus()
    {
        return Result();
    }

}
