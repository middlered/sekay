// Sekai.CharacterArchive.State.CardState
namespace Sekai.CharacterArchive.State;

class CardState
{
    public CardState(ScreenLayerCharacterArchive owner, CharacterArchivePageBase targetPage, Action<bool> setActiveInfoButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        goto B9;

    B6:
        goto B9;

    B7:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B8:

    B9:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CharacterArchive.State.CardState.CreateSortFilterDisplayStatus(/* … */);
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    private CharacterArchiveSortFilterData.SortMember ConvertSortMemberIndexToEnum(int index)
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
        if ((w19 & (1UL << 31)) != 0) goto B16;
        if (x21 == 0) goto B29;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.LE) goto B16;

    B9:
        if (x20 == 0) goto B29;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B28;

    B15:
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.GT) goto B9;

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        if (w8 == 0) goto B26;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        goto B19;

    B27:

    B28:
        CallIndirect(x8);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B29:
        UnresolvedCall();
    }

    private List<CharacterArchiveCardCell.ViewData> CreateShowViewData(CharacterArchiveSortFilterData setting)
    {
        // Generated implementations: 6, 364 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;
        // cmp w8, #1
        if (w9 == 0) goto B10;
        if (ArmCondition.EQ) goto B19;
        if (w8 != 0) goto B42;
        if (w8 == 0) goto B29;
        if (x20 != 0) goto B33;
        goto B30;

    B10:
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B42;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x1 != 0) goto B18;
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        goto B56;

    B19:
        if (w8 == 0) goto B54;
        if (x1 != 0) goto B39;
        goto B36;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x20 != 0) goto B28;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        goto B34;

    B29:
        UnresolvedCall();
        if (x20 != 0) goto B33;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:

    B34:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B41;

    B54:
        UnresolvedCall();
        if (x1 != 0) goto B39;

    B36:
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:

    B56:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B41:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B42:
        if (w8 == 0) goto B46;
        if (x20 == 0) goto B47;

    B44:
        if (x19 == 0) goto B50;

    B45:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        return Result();

    B46:
        UnresolvedCall();
        if (x20 != 0) goto B44;

    B47:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B45;

    B50:
        UnresolvedCall();
    }

    private SortFilterDisplayStatus CreateSortFilterDisplayStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B13;
        if (w8 == 0) goto B12;
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        if (x21 == 0) goto B13;

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B15;

    B12:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        if (x21 != 0) goto B7;

    B13:
        UnresolvedCall();

    B14:

    B15:
        CallIndirect(x8);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        CharacterArchive.SortFilterDisplayStatus.SetSortTypeCandidates(/* … */);
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        return Result();
    }

    private List<CharacterArchiveCardCell.ViewData> CreateViewData()
    {
        // Generated implementations: 1, 248 bytes total.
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
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterCardMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B73;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B6;

    B73:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B50;

    B75:
        CallIndirect(x9);
        if (x0 == 0) goto B50;

    B11:
        goto B13;

    B12:
        if (x20 == 0) goto B50;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x20 == 0) goto B52;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w9 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B76:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B51;
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveCardCell.ViewData>(/* … */);
        if (x19 == 0) goto B54;
        UnresolvedCall();

    B36:
        // cmp w8, #3
        if (ArmCondition.LT) goto B12;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B12;
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveCardCell.ViewData>(/* … */);
        if (x19 == 0) goto B53;
        UnresolvedCall();
        goto B12;

    B40:
        if (x21 == 0) goto B48;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);

    B48:
        if (x20 != 0) goto B57;
        return Result();

    B50:
        UnresolvedCall();
        goto B55;

    B51:
        UnresolvedCall();
        goto B55;

    B52:
        UnresolvedCall();
        goto B55;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B41;
        goto B48;

    B79:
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
        // Async MoveNext: 944 bytes, 56 blocks, 21 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CharacterArchive.State.BaseCharacterArchivePageState.DisposeAsset x3
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 956 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B5;
        return Result();

    B5:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public override void OnChangeSortDropdown(int selectedIndex)
    {
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        CharacterArchive.State.CardState.ConvertSortMemberIndexToEnum(/* … */);
        if (x20 == 0) goto B2;
        CharacterArchive.State.BaseCharacterArchivePageState.SaveLocalData(/* … */);
        TailCall(Sekai.CharacterArchive.State.CardState.RefreshAllPage);

    B2:
        UnresolvedCall();
    }

    private void OnChangeSortFilter(CharacterArchiveSortFilterData setting)
    {
        TailCall(Sekai.CharacterArchive.State.CardState.RefreshAllPage);
    }

    private void OnCloseFilterDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        CharacterArchive.State.BaseCharacterArchivePageState.SaveLocalData(/* … */);
        CharacterArchive.State.CardState.RefreshAllPage(/* … */);
        if (x20 == 0) goto B7;
        if (w8 == 0) goto B6;
        TailCall(Sekai.CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler);

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler);

    B7:
        UnresolvedCall();
    }

    public override void OnEnter()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B9;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        if (x20 == 0) goto B9;
        CharacterArchive.MissionNotice.Setup(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CharacterArchive.MissionNotice.ShowRoutine(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        CharacterArchive.State.CardState.CreateViewData(/* … */);
        UnresolvedCall();
        CharacterArchive.State.CardState.RefreshAllPage(/* … */);
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        return;

    B9:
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
        // Async MoveNext: 1288 bytes, 77 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CharacterArchiveCardLockSubWindowDialog.Setup x1
        // Async call: Sekai.Menu.ScreenLayerCardViewer.ViewData..ctor x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x5
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 4, 1684 bytes total.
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
        TailCall(Sekai.CharacterArchive.State.CardState.RefreshAllPage);

    B2:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    public override void OpenFilerDialog(Action<SortFilterDisplayStatus> onUpdateSortFilter)
    {
        // Generated implementations: 1, 120 bytes total.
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
        TailCall(Sekai.CharacterArchive.CharacterArchiveMemberFilterDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void RefreshAllPage()
    {
        // Generated implementations: 1, 396 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        CharacterArchive.State.CardState.CreateShowViewData(/* … */);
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

    public override SortFilterDisplayStatus get_CurrentSortFilterDisplayStatus()
    {
        return Result();
    }

}
