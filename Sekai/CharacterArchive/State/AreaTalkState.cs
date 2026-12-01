// Sekai.CharacterArchive.State.AreaTalkState
namespace Sekai.CharacterArchive.State;

class AreaTalkState
{
    public AreaTalkState(ScreenLayerCharacterArchive owner, CharacterArchivePageBase targetPage, Action<bool> setActiveInfoButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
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
        CharacterArchive.State.AreaTalkState.CreateSortFilterDisplayStatus(/* … */);
        TailCall(Unresolved);
    }

    private List<CharacterArchiveAreaTalkCell.ViewData> CreateShowViewData(CharacterArchiveSortFilterData setting)
    {
        // Generated implementations: 13, 2016 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B38;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        UnresolvedCall();

    B6:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B7:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B16;

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        CharacterUtility.UncheckedCharacterIdsToCheckedCharacterIds(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B38;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B16;
        if (x21 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B7;

    B16:
        if (x8 == 0) goto B38;
        if (w9 == 0) goto B21;
        if (w8 == 0) goto B53;
        if (x1 != 0) goto B55;
        goto B25;

    B21:
        if (w8 == 0) goto B60;
        if (x1 != 0) goto B62;
        goto B45;

    B53:
        UnresolvedCall();
        if (x1 != 0) goto B55;

    B25:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        if (x20 == 0) goto B35;
        if (x19 == 0) goto B38;

    B32:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        if (w8 == 0) goto B57;
        if (x1 != 0) goto B59;
        goto B40;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B32;

    B38:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        if (x1 != 0) goto B59;

    B40:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B59:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        return Result();

    B60:
        UnresolvedCall();
        if (x1 != 0) goto B62;

    B45:
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B62:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B30;
        goto B29;

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B6;
    }

    private SortFilterDisplayStatus CreateSortFilterDisplayStatus()
    {
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (w8 == 0) goto B5;
        goto B6;

    B5:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);

    B6:
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private List<CharacterArchiveAreaTalkCell.ViewData> CreateViewData()
    {
        // Generated implementations: 1, 112 bytes total.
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        MasterDataManager.GetMasterActionSetMap(/* … */);
        if (x0 == 0) goto B64;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B36;
        if (w8 == 0) goto B20;
        if (x22 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x22 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B37;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveAreaTalkCell.ViewData>(/* … */);
        if (x19 == 0) goto B39;
        UnresolvedCall();
        goto B5;

    B34:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        return Result();

    B36:
        UnresolvedCall();
        goto B40;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B64:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B35;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Dispose()
    {
        return;
    }

    private IEnumerator InitAllPage()
    {
        // Generated implementations: 7, 856 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        return;
    }

    private void OnChangeSortFilter(CharacterArchiveSortFilterData setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        APIManager.IsExecutingAPI(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        TailCall(Sekai.CharacterArchive.State.AreaTalkState.RefreshAllPage);

    B8:
        UnresolvedCall();
    }

    private void OnCloseFilterDialog()
    {
        if (x8 == 0) goto B7;
        CharacterArchive.State.BaseCharacterArchivePageState.SaveLocalData(/* … */);
        CharacterArchive.State.AreaTalkState.RefreshAllPage(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x0 == 0) goto B17;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        if (x20 == 0) goto B17;
        CharacterArchive.MissionNotice.Setup(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CharacterArchive.MissionNotice.ShowRoutine(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        CharacterArchive.State.AreaTalkState.CreateViewData(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        APIManager.IsExecutingAPI(/* … */);
        if (w0 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B16:
        CharacterArchive.State.AreaTalkState.CreateViewData(/* … */);
        UnresolvedCall();
        CharacterArchive.State.AreaTalkState.RefreshAllPage(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        CharacterArchive.State.BaseCharacterArchivePageState.ClearRefreshCoroutine(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B5;
        CharacterArchive.ScreenLayerCharacterArchive.ChangeEnableToggle(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnFinishedAreaTalk()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B6:
        ScreenManager.ShowBackground(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B9:
        if (w8 == 0) goto B15;

    B10:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B16;
        goto B20;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B13:
        if (x19 == 0) goto B20;
        ScreenLayerHeader.ShowScreen(/* … */);
        if (w8 != 0) goto B10;

    B15:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B16:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B20;
        ScreenLayerInsertNoti.Execute(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.FadeInLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.ScreenManager.FadeInLayer);

    B20:
        UnresolvedCall();
    }

    private void OnSelectedItem(int pageIndex, int dataIndex)
    {
        // Async MoveNext: 1600 bytes, 103 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.AssetBundleNames.GetActionSetName x1
        // Async call: Sekai.AssetBundleNames.GetCommonBGAreaAssetBundleName x2
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.CharacterArchiveAreaTalkLockSubWindowDialog.Setup x1
        // Async call: Sekai.MasterDataManager.GetMasterActionSet x1
        // Async call: Sekai.ScreenLayerHeader.HideScreen x1
        // Async call: Sekai.ScreenLayerScenario.SetupArchiveAreaScenario x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.FadeOutLayer x2
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.HideBackground x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x7
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1612 bytes total.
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
        TailCall(Sekai.CharacterArchive.State.AreaTalkState.RefreshAllPage);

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
        TailCall(Sekai.CharacterArchive.CharacterArchiveAreaTalkFilterDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void RefreshAllPage()
    {
        // Generated implementations: 1, 476 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        CharacterArchive.State.AreaTalkState.CreateShowViewData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        // cmp w8, #0
        CharacterArchive.ScreenLayerCharacterArchive.SetActiveNoContentsMessage(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B10;

    B7:
        if (x0 != 0) goto B11;
        goto B14;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B11:
        CharacterArchive.ScreenLayerCharacterArchive.ChangeEnableToggle(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        // fcmp s1, s0
        // cmp w8, #0
        // cmp w8, #2
        TailCall(Sekai.CharacterArchive.PageController.RefreshPage);

    B14:
        UnresolvedCall();
    }

    public override SortFilterDisplayStatus get_CurrentSortFilterDisplayStatus()
    {
        return Result();
    }

}
