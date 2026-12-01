// Sekai.CharacterArchive.State.StampState
namespace Sekai.CharacterArchive.State;

class StampState
{
    public StampState(ScreenLayerCharacterArchive owner, CharacterArchivePageBase targetPage, Action<bool> setActiveInfoButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        CallConstructor<CharacterArchive.State.BaseCharacterArchivePageState>(/* … */);
        if (x20 == 0) goto B6;
        // cmp w11, w9
        if (ArmCondition.HS) goto B7;
        // cmp w11, w9
        if (ArmCondition.LO) goto B8;

    B5:
        // cmp x9, x8
        goto B13;

    B6:
        goto B13;

    B7:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B8:

    B13:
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

    private List<CharacterArchiveStampCell.ViewData> CreateShowViewData(CharacterArchiveSortFilterData setting)
    {
        // Generated implementations: 4, 200 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B23;
        if (w10 == 0) goto B33;
        if (w9 == 0) goto B35;
        if (x19 != 0) goto B39;
        goto B36;

    B33:
        if (w9 == 0) goto B40;
        if (x19 != 0) goto B44;
        goto B41;

    B35:
        UnresolvedCall();
        if (x19 != 0) goto B39;

    B36:
        if (w10 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (x20 == 0) goto B20;
        if (x19 == 0) goto B23;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        return Result();

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B19;

    B23:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        if (x19 != 0) goto B44;

    B41:
        if (w10 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B17;
        goto B16;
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

    private List<CharacterArchiveStampCell.ViewData> CreateViewData()
    {
        // Generated implementations: 1, 288 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterStampMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B49;
        if (x9 == 0) goto B63;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B63:
        UnresolvedCall();
        goto B64;

    B9:

    B64:
        CallIndirect(x9);

    B11:
        if (x20 == 0) goto B44;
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
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x20 == 0) goto B45;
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
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveStampCell.ViewData>(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();
        goto B11;

    B34:
        if (x21 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x20 != 0) goto B50;
        return Result();

    B44:
        UnresolvedCall();
        goto B48;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B35;
        goto B42;

    B68:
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
        TailCall(Sekai.CharacterArchive.State.StampState.RefreshAllPage);
    }

    private void OnCloseFilterDialog()
    {
        if (x8 == 0) goto B3;
        CharacterArchive.State.BaseCharacterArchivePageState.SaveLocalData(/* … */);
        CharacterArchive.State.StampState.RefreshAllPage(/* … */);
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
        CharacterArchive.State.StampState.CreateViewData(/* … */);
        UnresolvedCall();
        CharacterArchive.State.StampState.RefreshAllPage(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        CharacterArchive.State.BaseCharacterArchivePageState.ClearRefreshCoroutine(/* … */);
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.RemoveScreen(/* … */);
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        CharacterArchive.State.BaseCharacterArchivePageState.ClearRefreshCoroutine(/* … */);
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnSelectedItem(int pageIndex, int dataIndex)
    {
        // Async MoveNext: 1268 bytes, 76 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CharacterArchiveStampLockSubWindowDialog.Setup x1
        // Async call: Sekai.Menu.ScreenLayerStampViewer.ViewData..ctor x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x5
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 4, 1664 bytes total.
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
        TailCall(Sekai.CharacterArchive.State.StampState.RefreshAllPage);

    B2:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    public override void OpenFilerDialog(Action<SortFilterDisplayStatus> onUpdateSortFilter)
    {
        // Generated implementations: 1, 188 bytes total.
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
        // Generated implementations: 1, 372 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        CharacterArchive.State.StampState.CreateShowViewData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        // cmp w8, #0
        CharacterArchive.ScreenLayerCharacterArchive.SetActiveNoContentsMessage(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B10;

    B7:
        if (x8 != 0) goto B11;
        goto B13;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        // fcmp s1, s0
        // cmp w8, #0
        // cmp w8, #2
        TailCall(Sekai.CharacterArchive.PageController.RefreshPage);

    B13:
        UnresolvedCall();
    }

    public override SortFilterDisplayStatus get_CurrentSortFilterDisplayStatus()
    {
        return Result();
    }

}
