// Sekai.CharacterArchive.State.AchieveState
namespace Sekai.CharacterArchive.State;

class AchieveState
{
    public AchieveState(ScreenLayerCharacterArchive owner, CharacterArchivePageBase targetPage, Action<bool> setActiveInfoButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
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
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private List<CharacterArchiveAchieveCell.ViewData> CreateViewData()
    {
        // Generated implementations: 3, 212 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetCharacterMissionV2Map(/* … */);
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B18:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        return;
    }

    private void OnChangePage(List<CharacterArchivePageBase> dummyPages, int index)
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
        // cmp w8, w19
        if (ArmCondition.EQ) goto B31;
        if (x22 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B5:
        UnityEngine.Debug.LogError(/* … */);

    B6:

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        // cmp w8, w21
        if (ArmCondition.GE) goto B17;
        if (x23 != 0) goto B18;
        goto B20;

    B17:
        // cmp w8, w9
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetRange(/* … */);
        if (x23 == 0) goto B20;

    B18:
        // cmp w11, w10
        if (ArmCondition.HS) goto B22;

    B20:
        if (w8 != 0) goto B24;
        goto B23;

    B22:
        // cmp x9, x8
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B33;
        CharacterArchive.AchievePage.Refresh(/* … */);
        CharacterArchive.State.BaseCharacterArchivePageState.SetRefreshCoroutine(/* … */);
        goto B6;

    B27:
        if (x23 == 0) goto B34;
        System.Object.GetType(/* … */);
        System.String.Format(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B35;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void OnChangeSortDropdown(int selectedIndex)
    {
        return;
    }

    private void OnClickChangeExMissionButton(int pageIndex, int dataIndex)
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
        if (x0 == 0) goto B27;
        // cmp w1, w8
        if (ArmCondition.GE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B27;
        // cmp w8, #0
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        CharacterArchive.PageController.RefreshPage(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        // cmp w19, #0
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        // cmp w12, w11
        if (ArmCondition.HS) goto B14;

    B12:
        if (x0 != 0) goto B15;
        goto B27;

    B14:
        // cmp x10, x9
        if (x0 == 0) goto B27;

    B15:
        // cmp w8, w21
        if (ArmCondition.GE) goto B19;
        if (w8 == 0) goto B20;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;
        goto B21;

    B19:
        // cmp w8, w9
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetRange(/* … */);
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B21:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B27;
        CharacterArchive.AchievePage.RegisterButtonActions(/* … */);
        CharacterArchive.AchievePage.DummyRefresh(/* … */);

    B23:
        if (x8 == 0) goto B27;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B27;
        LocalCharacterMissionDisplayStatusDataExtensions.GetLastLastMissionDisplayStatus(/* … */);
        LocalCharacterMissionDisplayStatusDataExtensions.SetDisplayStatus(/* … */);
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    private void OnClickExMissionPointPlusButton(int pageIndex, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        // cmp w1, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B10;
        ExMissionAdditionPointDialog.Setup(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnClickPositiveButton(int characterId, CharacterMissionType characterMissionType, int addProgress)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.AchieveState.<>c__DisplayClass19_0>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterMissionAddProgressToExRequest>(/* … */);
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.PutCharacterMissionAddProgressToExAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public override void OnEnter()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        if (x20 == 0) goto B16;
        CharacterArchive.MissionNotice.Setup(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        CharacterArchive.MissionNotice.Hide(/* … */);
        CharacterArchive.State.AchieveState.CreateViewData(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B19;
        if (x1 == 0) goto B12;

    B18:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;

    B9:
        CallIndirect(x9);

    B10:
        CharacterArchive.State.AchieveState.RefreshAllPage(/* … */);
        return;

    B19:
        UnresolvedCall();
        if (x1 != 0) goto B18;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B9;
        goto B10;

    B16:
        UnresolvedCall();
    }

    private void OnFinishedCharacterMissionAddProgressToExAPI(APICore<CharacterMissionAddProgressToExRequest, UserCharacterMissionV2Response> apiCore, CharacterMissionType characterMissionType, int addProgress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x21 == 0) goto B13;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B12;
        CallIndirect(x9);
        CharacterArchiveMissionUtility.GetMissionTitle(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B13;
        ScreenLayerInsertNoti.Execute(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnSelectedItem(int pageIndex, int dataIndex)
    {
        // Async MoveNext: 604 bytes, 33 blocks, 11 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CharacterMissionDetailDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 616 bytes total.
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
        return;
    }

    public override void OnUpdate()
    {
        return;
    }

    public override void OpenFilerDialog(Action<SortFilterDisplayStatus> onUpdateSortFilter)
    {
        return;
    }

    private void RefreshAllPage()
    {
        // Generated implementations: 1, 736 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B8;

    B5:
        if (x0 != 0) goto B9;
        goto B12;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B9:
        CharacterArchive.ScreenLayerCharacterArchive.SetActiveNoContentsMessage(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        // fcmp s1, s0
        // cmp w8, #0
        // cmp w8, #2
        TailCall(Sekai.CharacterArchive.PageController.RefreshPage);

    B12:
        UnresolvedCall();
    }

    private void SetDisplayMode(int characterId, int characterMissionV2Id, ViewMode viewMode)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        LocalCharacterMissionDisplayStatusDataExtensions.GetLastLastMissionDisplayStatus(/* … */);
        LocalCharacterMissionDisplayStatusDataExtensions.SetDisplayStatus(/* … */);
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    public override SortFilterDisplayStatus get_CurrentSortFilterDisplayStatus()
    {
        return Result();
    }

}
