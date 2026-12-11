// Sekai.ScreenLayerHome
namespace Sekai;

class ScreenLayerHome
{
    public ScreenLayerHome()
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
        if (x0 == 0) goto B26;
        if (w8 == 0) goto B25;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B25;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B25;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B25;
        UnresolvedCall();
        // cmp w8, #8
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #9
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #0xa
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #0xb
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #0xc
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #0xd
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #0xe
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // tst w8, #0xfffffff0
        if (ArmCondition.EQ) goto B25;
        UnresolvedCall();
        // cmp w8, #0x10
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #0x11
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #0x12
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #0x13
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        // cmp w8, #0x14
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void ApplyDisplayMode(ScreenLayerHome.HomeDisplayMode mode)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B45;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B45;

    B6:
        // cmp w20, #1
        ScreenManager.EnableRenderArea(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B11;
        ScreenLayerHome.SetMemberIllustUiVisible(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        CP.GameObjectUtility.OrNull<object>(/* … */);
        if (x0 == 0) goto B15;
        HomeMemberIllustView.Show(/* … */);
        goto B15;

    B11:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B13:
        CP.GameObjectUtility.OrNull<object>(/* … */);
        if (x0 == 0) goto B15;

    B14:
        HomeMemberIllustView.Hide(/* … */);

    B15:
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B17:
        if (w8 == 0) goto B25;

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B19:
        if (w9 == 0) goto B28;

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B31;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B23:
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B26:
        if (x0 == 0) goto B45;
        // cmp w20, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B20;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B29:
        // cmp w20, #1
        if (w8 == 0) goto B36;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;

    B31:
        // cmp w20, #1
        if (ArmCondition.NE) goto B39;

    B32:
        TailCall(Sekai.ScreenLayerHome.RefreshMemberIllustAreaTalkBadge);

    B33:
        ScreenLayerHome.SetMemberIllustUiVisible(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B34:
        UnresolvedCall();
        CP.GameObjectUtility.OrNull<object>(/* … */);
        if (x0 != 0) goto B14;
        goto B15;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B37:
        if (x0 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B32;

    B39:
        if (w9 == 0) goto B43;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;

    B41:
        if (x0 == 0) goto B45;
        TailCall(UnityEngine.GameObject.SetActive);

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B41;

    B44:
        return;

    B45:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayer.Awake(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B45;
        goto B36;

    B4:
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
        ScreenLayer.Awake(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;

    B45:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B36;
        ScreenLayerArea.Play(/* … */);
        if (x8 == 0) goto B36;
        if (x23 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B37;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B36;
        if (x22 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B15;
        // cmp x9, x1
        if (ArmCondition.NE) goto B37;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<FriendInviteNoticeMonitor>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B18;
        // cmp x9, x1
        if (ArmCondition.NE) goto B37;

    B18:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B49;
        // cmp x9, x1
        if (ArmCondition.NE) goto B37;
        // cmp x9, x1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        if (x21 != 0) goto B26;
        goto B36;

    B49:
        UnresolvedCall();
        if (x21 == 0) goto B36;

    B26:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x20 != 0) goto B32;
        goto B36;

    B31:
        UnresolvedCall();
        if (x20 == 0) goto B36;

    B32:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B44;
        // cmp x9, x1
        if (ArmCondition.NE) goto B37;

    B44:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B36;
        TailCall(Sekai.UserDataManager.add_OnUpdateUserInvitation);

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    private bool CanShowMemberIllust(bool isPreferred)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.HomeMemberIllustView.HasAnyDisplaySlot);

    B9:
        UnresolvedCall();
    }

    private void CancelMemberIllustModeSwitchToArea()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B3;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B3:
        return;
    }

    public void ChangeArea(int areaId, bool forceReloadResource = false)
    {
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = AreaController.IsChangingArea;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B12;
        ScreenLayerArea.IsSpiritArea(/* … */);
        if (x0 == 0) goto B12;
        ScreenLayerArea.IsSpiritArea(/* … */);
        // tst w8, w9
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x23 == 0) goto B12;
        if (x21 == 0) goto B12;
        AreaController.ChangeArea(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void ChangeAreaAndFocusShop(MenuScreenType screenType, int areaId, int shopId = 0, object commonValue, bool open = false)
    {
        // Generated implementations: 2, 316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<ScreenLayerHome.<>c__DisplayClass287_0>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        ScreenLayerArea.IsSpiritArea(/* … */);
        if (x0 == 0) goto B11;
        ScreenLayerArea.IsSpiritArea(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x24 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        // tst w8, w9
        AreaController.ChangeArea(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private IEnumerator ChangeScreen(MenuScreenType targetScreenType, object commonValue)
    {
        // Generated implementations: 6, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<ScreenLayerHome.<ChangeScreen>d__289>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    private static UniTask CheckChallengeLivePlayDayReward()
    {
        // Async MoveNext: 916 bytes, 53 blocks, 23 conditional branches.
        // Async call: Sekai.DialogUtility.ShowChallengeLivePlayDayRewardDialogIfNeeded x1
        // Generated implementations: 2, 928 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask CheckExistAchievedMission()
    {
        // Async MoveNext: 984 bytes, 55 blocks, 20 conditional branches.
        // Async call: Sekai.ScreenLayerHome.CheckExistAchievedMissionCore x1
        // Async call: System.Int32.ToString x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 2, 996 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<int> CheckExistAchievedMissionCore()
    {
        // Async MoveNext: 1652 bytes, 86 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.ScreenLayerHome.IsTargetArchivedMissionBadge x1
        // Async call: Sekai.UserDataManager.GetMissionStatusMap x1
        // Async call: System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values x1
        // Generated implementations: 2, 1744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask CheckExistHomeRefresh()
    {
        // Async MoveNext: 2116 bytes, 125 blocks, 39 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.HomeUtility.GetHomeAPIRefreshableTypes x1
        // Async call: Sekai.HomeUtility.GetUserHomeRefreshRequestAsync x1
        // Async call: Sekai.ScreenLayerArea.ClearUserHomeRefreshParam x1
        // Async call: Sekai.ScreenLayerHome.ShouldWaitForAreaHomeRefreshAPI x1
        // Async call: Sekai.ScreenLayerHome.UpdateHomeRefresh x2
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.ReleaseLoadingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 2128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CheckExistNotices()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerHome.CheckExistPresent(/* … */);
        ScreenLayerHome.CheckExistUpdateFriendNotices(/* … */);
        StoryUtility.CheckUnreadUnitStory(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.CheckUnreadArchiveEventStory(/* … */);
        StoryViewUtility.HasUnreadArchivePairEpisode(/* … */);
        EventUtility.CheckNewArchiveEvent(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        GachaUtility.CanSpinAnyColorfulPassOrDailyFreeGacha(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        ScreenLayerHome.RefreshMemberIllustAreaTalkBadge(/* … */);

    B19:
        return;

    B9:
        UnresolvedCall();
    }

    private void CheckExistPresent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = UserDataManager.PresentCount;
        if (x20 == 0) goto B7;
        // cmp w0, #0
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = UserDataManager.PresentCount;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B7;
        CallIndirect(x9);
        return;

    B7:
        UnresolvedCall();
    }

    private void CheckExistUpdateFriendNotices()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        FriendUtility.GetValidateFriendRequests(/* … */);
        if (x0 == 0) goto B5;
        if (x0 != 0) goto B6;
        goto B9;

    B5:
        if (x0 == 0) goto B9;

    B6:
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        InvitationUtility.GetReceivedCount(/* … */);
        if (x19 == 0) goto B9;
        // cmp w0, #0
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private UniTask CheckInheritLimitWarning()
    {
        // Async MoveNext: 1316 bytes, 74 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.EventUtility.GetMasterEventInSession x1
        // Async call: Sekai.EventUtility.ShowInheritLimitStartDialog x1
        // Async call: Sekai.EventUtility.get_CheckPlayableInSession x1
        // Async call: Sekai.InheritLimitData.Exists x1
        // Async call: Sekai.InheritLimitData.Remove x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask CheckInheritTokenComplete()
    {
        // Async MoveNext: 1508 bytes, 78 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UIUtility.ExecuteTopicAPI x1
        // Async call: Sekai.UserDataManager.GetUnreadTopics x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CheckNeedRefreshArea()
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B68;
        _ = AreaController.SpawnTree;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B68;
        _ = AreaObjectWorldTree.Master;
        if (x0 == 0) goto B68;
        if (x21 == 0) goto B68;
        MasterDataManager.GetMasterAreaSpiritWorldTreesInArea(/* … */);
        if (x0 == 0) goto B6;
        if (w9 == 0) goto B87;
        if (x1 == 0) goto B88;

    B86:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B91;
        goto B68;

    B87:
        UnresolvedCall();
        if (x1 != 0) goto B86;

    B88:
        if (w10 != 0) goto B90;
        UnresolvedCall();

    B90:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;

    B91:
        if (x9 == 0) goto B92;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B92:
        UnresolvedCall();
        goto B93;

    B29:

    B93:
        CallIndirect(x9);

    B94:
        if (x21 == 0) goto B69;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B99;
        if (x21 == 0) goto B70;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if (x0 == 0) goto B71;
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B98;
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B94;

    B98:
        if (x23 != 0) goto B52;
        goto B100;

    B99:
        if (x23 == 0) goto B100;

    B52:
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);

    B100:
        if (x22 != 0) goto B73;
        if (x21 == 0) goto B6;
        _ = AreaObjectWorldTree.Master;
        if (x0 == 0) goto B68;
        // cmp w8, w9
        if (ArmCondition.NE) goto B6;
        _ = AreaObjectWorldTree.WorldTreeId;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B6;
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B68;
        AreaController.RefreshArea(/* … */);
        return;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B72;

    B70:
        UnresolvedCall();
        goto B72;

    B71:
        UnresolvedCall();

    B72:

    B73:
        UnresolvedCall();
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B52;
        goto B100;

    B83:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask CheckObtainMaterialAutoExchangeMusicVocal()
    {
        // Async MoveNext: 2332 bytes, 133 blocks, 52 conditional branches.
        // Async call: Sekai.DialogUtility.ShowGetResourceScrollDialogAsync x2
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ScreenLayerHome.CreateAutoExchangeVocalDisplayResources x1
        // Async call: Sekai.WordingManager.Get x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 4, 2484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask CheckReReflectProduct()
    {
        // Async MoveNext: 1900 bytes, 100 blocks, 37 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Purchase.PurchaseManager.ExistsReReflectReceipt x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 4, 1932 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CheckUnreadStory()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<ScreenLayerHome.<>c__DisplayClass252_0>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B7;
        // cmp x8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void CleanupMemberIllustEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (w8 != 0) goto B11;
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        if (w8 == 0) goto B20;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B14:
        if (w8 == 0) goto B24;

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B28;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w20 == 0) goto B32;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        AssetBundleUtility.UnloadAssetBundle(/* … */);

    B32:
        if (w21 == 0) goto B36;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        TailCall(Sekai.AssetBundleUtility.UnloadAssetBundle);

    B36:
        return;
    }

    private UniTask CloseEnterLoadingCoverAsync(CancellationToken ct)
    {
        // Async MoveNext: 1072 bytes, 58 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.HomeMemberIllustEnterLoadingCover.Release x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1084 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask CompleteBootAfterPreloadAsync(int generation, bool skipEnterPreload)
    {
        // Async MoveNext: 1384 bytes, 88 blocks, 35 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.HomeMemberIllustEnterPreparer.PreloadOnBootAsync x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenLayerHome.EnsureMemberIllustViewOnBoot x1
        // Async call: Sekai.ScreenLayerHome.get_EnterPreparer x1
        // Generated implementations: 2, 1396 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UserResource[] CreateAutoExchangeVocalDisplayResources(UserObtainedMaterialAutoExchangeMusicVocal[] exchanges, HashSet<int> alreadyOwnedMusicVocalIds, long receivedAt, out HashSet<int> duplicatedMusicVocalIds)
    {
        // Generated implementations: 16, 1560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B129;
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
        UnresolvedCall();

    B129:
        UnresolvedCall();
        CallConstructor<ScreenLayerHome.<>c__DisplayClass217_0>(/* … */);
        if (w8 == 0) goto B5;
        if (x24 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x24 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x25 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x25 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B19;
        if (x25 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x25 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x25 != 0) goto B29;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B32;
        if (x25 != 0) goto B36;
        goto B33;

    B32:
        UnresolvedCall();
        if (x25 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x26 != 0) goto B42;
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToHashSet<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B128;
        UnresolvedCall();
        // cmp x8, #0
        if (ArmCondition.LE) goto B73;
        if (w8 == 0) goto B76;

    B45:
        if (x25 != 0) goto B49;
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B77;
        if (x26 == 0) goto B78;

    B51:
        if (w8 == 0) goto B81;

    B52:
        if (x27 != 0) goto B56;
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B128;
        if (x21 == 0) goto B82;
        // cmp w8, #1
        if (x25 == 0) goto B114;
        if (ArmCondition.LT) goto B83;
        goto B62;

    B61:
        // cmp w20, w8
        if (ArmCondition.GE) goto B83;

    B62:
        if (x8 == 0) goto B128;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B128;
        // cmp w8, #1
        if (ArmCondition.LT) goto B61;
        goto B67;

    B66:
        // cmp w28, w8
        if (ArmCondition.GE) goto B61;

    B67:
        if (x23 == 0) goto B128;
        if (w8 == 0) goto B71;
        TimeUtility.IsPassedTime(/* … */);
        if (w0 == 0) goto B66;
        goto B72;

    B71:
        UnresolvedCall();
        TimeUtility.IsPassedTime(/* … */);
        if (w0 == 0) goto B66;

    B72:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B66;

    B73:
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (w8 != 0) goto B45;

    B76:
        UnresolvedCall();
        goto B45;

    B77:
        UnresolvedCall();
        if (x26 != 0) goto B51;

    B78:
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B52;

    B81:
        UnresolvedCall();
        goto B52;

    B82:
        // cmp w8, #1
        if (ArmCondition.GE) goto B127;

    B83:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B86;
        if (x23 != 0) goto B90;
        goto B87;

    B86:
        UnresolvedCall();
        if (x23 != 0) goto B90;

    B87:
        if (w9 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B90:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToHashSet<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B93;
        if (x0 == 0) goto B128;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);

    B93:
        if (x25 == 0) goto B128;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        if (x21 != 0) goto B100;
        if (w9 != 0) goto B99;
        UnresolvedCall();

    B99:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B100:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B102;
        UnresolvedCall();

    B102:
        if (x20 != 0) goto B106;
        if (w9 != 0) goto B105;
        UnresolvedCall();

    B105:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B106:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B109;
        if (x20 != 0) goto B113;
        goto B110;

    B109:
        UnresolvedCall();
        if (x20 != 0) goto B113;

    B110:
        if (w9 != 0) goto B112;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B113:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B114:
        if (ArmCondition.LT) goto B83;
        goto B117;

    B116:
        // cmp w19, w8
        if (ArmCondition.GE) goto B83;

    B117:
        if (x8 == 0) goto B128;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B128;
        // cmp w8, #1
        if (ArmCondition.LT) goto B116;

    B121:
        if (x8 == 0) goto B128;
        if (w8 != 0) goto B124;
        UnresolvedCall();

    B124:
        TimeUtility.IsPassedTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B128;
        // cmp w24, w8
        if (ArmCondition.LT) goto B121;
        goto B116;

    B127:

    B128:
        UnresolvedCall();
    }

    private void CreateHomeMemberIllustView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B10:
        if (w8 == 0) goto B25;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B17:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        if (x0 == 0) goto B27;
        TailCall(Sekai.HomeMemberIllustView.Hide);

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B27:
        UnresolvedCall();
    }

    private CommonTextListCellViewData[] CreateWebPurchaseListViewDataArray(MasterBillingShopItem[] reflectedItems)
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    internal UniTask DebugStallAsync(HomeStallPoint point, CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    private void DisableAreaOperation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        AreaController.SetActive(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        AreaController.PauseWorld(/* … */);
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B16;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B12:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        AreaTalkBalloonController.HidePause(/* … */);

    B16:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B20:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        AreaDataController.DeactiveIconObjects(/* … */);
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        TailCall(Sekai.AreaDataController.SetEnableTapEvent);

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void DisposePreloadedMemberIllustEnterResources()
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
        HomeMemberIllustView.DisposePreparedResources(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.HomeMemberIllustView.ReleaseHeldMemorialMovie);

    B9:
        UnresolvedCall();
    }

    private void EnableAllButtons(bool isEnable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerHome.EnableButton(/* … */);
        goto B4;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void EnableAreaOperation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        AreaController.SetActive(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        AreaController.ResumeWorld(/* … */);
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B19;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B12:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        AreaDataController.ActiveIconObjects(/* … */);
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        AreaDataController.SetEnableTapEvent(/* … */);

    B19:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B35;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B23:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        TailCall(Sekai.AreaTalkBalloonController.ShowResume);

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    private void EnableButton(CustomButton button, bool isEnable)
    {
        // Generated implementations: 1, 96 bytes total.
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
        if (x20 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B66;
        if (x20 == 0) goto B67;

    B5:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B64:
        if (x9 == 0) goto B65;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B65:
        UnresolvedCall();
        goto B69;

    B66:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B67:
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B64;

    B15:
        UnresolvedCall();

    B16:

    B69:
        CallIndirect(x9);

    B18:
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x20 == 0) goto B48;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B18;

    B36:
        if (x20 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x19 != 0) goto B51;
        return;

    B46:
        UnresolvedCall();
        goto B50;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B37;
        goto B44;

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void EnsureMemberIllustUiCanvasGroups()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B19;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x20 == 0) goto B32;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B17:
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B20:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        goto B24;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B24:
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();

    B27:
        if (x20 == 0) goto B32;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B30:
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B31:
        UnresolvedCall();
        return;

    B32:
        UnresolvedCall();
    }

    private void EnsureMemberIllustViewOnBoot()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B6:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        HomeMemberIllustConstants.IsHomeMemberIllustPublished(/* … */);
        if (w0 == 0) goto B18;
        if (x20 == 0) goto B11;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B14;

    B11:
        if (x21 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        goto B18;

    B14:
        // cmp x8, x9
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;

    B16:
        ScreenLayerHome.CreateHomeMemberIllustView(/* … */);
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B18:
        return;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B20:
        if (x0 == 0) goto B22;
        TailCall(Sekai.HomeMemberIllustView.Setup);

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void EnsureRenderAreaForDisplayMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.EnableRenderArea);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private UniTask ExecuteAutoSelectPanelMission()
    {
        // Async MoveNext: 1844 bytes, 111 blocks, 44 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterPanelMissionInSession x1
        // Async call: Sekai.PostUserStampCardSelectAPI..ctor x1
        // Async call: Sekai.UserDataManager.GetPanelMissionCampaign x1
        // Async call: Sekai.UserPanelMissionCampaignRequest..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1964 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecuteEventMissionApi(int[] ids, int eventMissionSelectableRewardId)
    {
        // Async MoveNext: 2056 bytes, 107 blocks, 42 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PutUserMissionReceiveAPI..ctor x1
        // Async call: Sekai.UserMissionReceiveRequest..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ExecuteNotice()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x0 == 0) goto B16;
        ScreenLayerInsertNoti.ExecuteFriendInviteNoitce(/* … */);
        if (x0 == 0) goto B16;
        ScreenLayerInsertNoti.Execute(/* … */);
        if (x0 == 0) goto B16;
        _ = ScreenLayerInsertNoti.ShowAnyNotice;
        if ((w0 & (1UL << 0)) != 0) goto B13;
        MissionUtility.HasBeginnerMissions(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B16;
        _ = ScreenLayerInsertNoti.ShowAnyNotice;
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B13:
        return;

    B14:
        if (x0 == 0) goto B16;
        TailCall(Sekai.HomeMissionNoti.FadeIn);

    B16:
        UnresolvedCall();
    }

    private UniTask ExecuteRankLivePenaltyAPIIfNeedAsync()
    {
        // Async MoveNext: 1256 bytes, 66 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.RankMatchUtility.ExecuteReportPenaltyApiForLive x1
        // Async call: Sekai.RankMatchUtility.GetLatestLocalCachePenaltyJudgeStartAt x1
        // Async call: Sekai.RankMatchUtility.TryGetLatestResultIfInvalidLive x1
        // Async call: Sekai.RankMatchUtility.UpdateLiveTopDialogReportType x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecuteRankMatchingPenaltyAPIIfNeedAsync()
    {
        // Async MoveNext: 1336 bytes, 73 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.RankMatchUtility.ExecuteReportPenaltyApiForMatching x1
        // Async call: Sekai.RankMatchUtility.GetEventState x2
        // Async call: Sekai.RankMatchUtility.GetLatestLocalCachePenaltyJudgeStartAt x1
        // Async call: Sekai.RankMatchUtility.GetLatestLocalCachePenaltyReportType x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchSeason x1
        // Async call: Sekai.RankMatchUtility.TryGetLatestLocalCachePenaltyReportSeasonId x1
        // Async call: Sekai.RankMatchUtility.UpdateLiveTopDialogReportType x1
        // Async call: Sekai.RankMatchUtility.UpdateLocalCachePenaltyReport x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<WebPaymentReflectionResult> ExecuteWebPaymentReflectionAPI()
    {
        // Async MoveNext: 1752 bytes, 86 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PostUserWebPaymentAPI..ctor x1
        // Async call: Sekai.WebPayments.WebPaymentReflectionResult..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask FadeInAreaInfo()
    {
        // Async MoveNext: 1040 bytes, 61 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.HomeAreaInfo.FadeInAndOut x1
        // Async call: Sekai.ScreenLayerHome.SetAreaName x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask FadeOutModeEffectAsync(CancellationToken ct)
    {
        // Async MoveNext: 1908 bytes, 116 blocks, 44 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.AssetBundleUtility.UnloadAssetBundle x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.ParticleSystem.Stop x1
        // Generated implementations: 2, 1920 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void FallBackToAreaOnEnter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        ScreenLayerHome.RecoverFromInterruptedModeSwitch(/* … */);
        if (x0 == 0) goto B4;
        HomeMemberIllustView.ReleaseHeldMemorialMovie(/* … */);
        TailCall(Sekai.ScreenLayerHome.ApplyDisplayMode);

    B4:
        UnresolvedCall();
    }

    private KeyValuePair<Tuple<string, int>, UserMissionStatus>[] GetCompleteBonusMissions()
    {
        // Generated implementations: 1, 380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        UserDataManager.GetMissionStatusMap(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    private static CanvasGroup GetOrAddCanvasGroup(GameObject target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public override object GetStackObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
        return Result();
    }

    private bool HasAnyUnreadActionSet()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B28;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerHome.IsAvailableArea(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x21 == 0) goto B30;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AreaUtility.CheckDisplayTimeLineType(/* … */);
        if (w0 == 0) goto B21;
        ScreenLayerHome.HasUnreadScenario(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        AreaUtility.CheckDisplayTimeLineType(/* … */);
        if (w0 == 0) goto B7;
        ScreenLayerHome.HasUnreadScenario(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B27:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B29;

    B28:

    B29:
        return Result();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B29;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool HasUnreadScenario(UserActionSet[] actionSets, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        // cmp w8, #0
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B7;

    B5:
        AreaUtility.IsMatchAreaTimeType(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B6:
        // cmp w8, w9
        if (ArmCondition.GE) goto B18;

    B7:
        if (x9 == 0) goto B19;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w27, w8
        if (ArmCondition.HS) goto B20;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterActionSet(/* … */);
        if (x0 == 0) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B18:
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private static bool HasUnreadScenarioInTime(UserArea userArea, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B6;
        AreaUtility.CheckDisplayTimeLineType(/* … */);
        if (w0 == 0) goto B7;

    B5:
        TailCall(Sekai.ScreenLayerHome.HasUnreadScenario);

    B6:
        UnresolvedCall();
        AreaUtility.CheckDisplayTimeLineType(/* … */);
        if (w0 != 0) goto B5;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void HideMissionNotiTemporary()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.HomeMissionNoti.SetDefaultPosition);

    B5:
        UnresolvedCall();
    }

    public void HideUICover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B17:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void HomeStartPostProcess()
    {
        // Async MoveNext: 9692 bytes, 618 blocks, 241 conditional branches.
        // Async call: CP.Extensions.StringExtensions.IsNullOrEmpty x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x6
        // Async call: Sekai.AreaDataController.SetEnableTapEvent x1
        // Async call: Sekai.CommunityReportUtility.ShowThanksCommunityReportSubWindow x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.OutGameController.PlayBgm x1
        // Async call: Sekai.ScenarioUtility.PlaySpecialStoryEpisode x1
        // Async call: Sekai.ScreenLayerHome.CheckChallengeLivePlayDayReward x1
        // Async call: Sekai.ScreenLayerHome.CheckObtainMaterialAutoExchangeMusicVocal x1
        // Async call: Sekai.ScreenLayerHome.ExecuteNotice x1
        // Async call: Sekai.ScreenLayerHome.ExecuteRankLivePenaltyAPIIfNeedAsync x1
        // Async call: Sekai.ScreenLayerHome.ExecuteRankMatchingPenaltyAPIIfNeedAsync x1
        // Async call: Sekai.ScreenLayerHome.IfNecessaryOpenPreTimeLimitExchangeTicketDialog x1
        // Async call: Sekai.ScreenLayerHome.OpenAppReviewDialog x1
        // Async call: Sekai.ScreenLayerHome.ReflectWebPayments x1
        // Async call: Sekai.ScreenLayerHome.ShowBondRankRewardDialogIfNeeded x1
        // Async call: Sekai.ScreenLayerHome.ShowCustomMusicScoreBanInfoDialogsAsync x1
        // Async call: Sekai.ScreenLayerHome.ShowNewsDialogAsync x1
        // Async call: Sekai.ScreenLayerHome.ShowSerialCodeCampaign x1
        // Async call: Sekai.ScreenManager.PushScreenStack x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.ShowBackground x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowKickoutMessage x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x6
        // Async call: System.Object..ctor x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Inequality x3
        // Generated implementations: 8, 10456 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private UniTask<MenuScreenType> IfNecessaryOpenPreTimeLimitExchangeTicketDialog()
    {
        // Async MoveNext: 4084 bytes, 214 blocks, 71 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleNames.GetMaterialThumbnailName x1
        // Async call: Sekai.AssetBundleUtility.LoadAsset<object> x1
        // Async call: Sekai.ExchangeTicketTimeLimitNoticeDialog.Refresh x1
        // Async call: Sekai.ExchangeTicketTimeLimitNoticeDialog.ViewData..ctor x1
        // Async call: Sekai.MasterDataManager.GetMasterMaterial x1
        // Async call: Sekai.MaterialExchangeUtility.GetAlivableExchangeSummries x1
        // Async call: Sekai.MaterialExchangeUtility.GetEndAtTimeStamp x1
        // Async call: Sekai.MaterialExchangeUtility.GetHasUserMaterialFrom x1
        // Async call: Sekai.MaterialExchangeUtility.SaveShowPreTimeLimit x1
        // Async call: Sekai.MaterialExchangeUtility.ShouldShowPreTimeLimit x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.TimeUtility.GetCurrentTime x1
        // Async call: Sekai.TimeUtility.IsWithinCurrentTime x1
        // Async call: Sekai.TimeUtility.TimestampToDateTime x1
        // Async call: System.Action..ctor x2
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x11
        // Async call: System.Comparison<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.DateTime.op_Subtraction x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x4
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.TimeSpan.get_TotalHours x1
        // Generated implementations: 9, 4620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask InitComponentAsync()
    {
        // Async MoveNext: 3904 bytes, 278 blocks, 114 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AreaController.RefreshMemoryEffect x1
        // Async call: Sekai.AreaController.get_IsChangingArea x1
        // Async call: Sekai.GoogleAchievementUtility.ReportAchievementsByUserRank x1
        // Async call: Sekai.Mysekai.HarvestUtility.ShowHarvestPointSummary x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ShowPlayerRankUpDialogIfNeededAsync x1
        // Async call: Sekai.ScreenLayerHome.HideUICover x1
        // Async call: Sekai.ScreenLayerHome.PlayCurrentAreaBGM x1
        // Async call: Sekai.ScreenLayerHome.Refund x1
        // Async call: Sekai.ScreenLayerHome.ReleaseMemberIllustEnterFocusHold x3
        // Async call: Sekai.ScreenLayerHome.ReturnTitleDialog x1
        // Async call: Sekai.ScreenLayerHome.SetEnableAreaObjectTap x1
        // Async call: Sekai.ScreenLayerHome.ShowHomeContents x1
        // Async call: Sekai.ScreenLayerHome.ShowLoginStory x1
        // Async call: Sekai.ScreenManager.ShowLoadingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.TimeUtility.IsDateChange x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 4104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private ValueTuple<GameObject, ParticleSystem[]> InstantiateEffectFromBundle(AssetBundleLoader loader, string prefabName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B18;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B5:
        goto B17;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B7:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B14:
        if (x21 == 0) goto B18;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_playOnAwake(/* … */);
        UnityEngine.ParticleSystem.Stop(/* … */);
        UnityEngine.ParticleSystem.Clear(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B14;

    B16:
        UnityEngine.LayerMask.NameToLayer(/* … */);
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B17:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    private static bool IsAreaBootCompleted()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x19 == 0) goto B14;
        if (x8 == 0) goto B13;
        return Result();

    B13:
        // cmp w8, #1
        return Result();

    B14:
        UnresolvedCall();
    }

    private static bool IsAvailableArea(UserArea userArea)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B9;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B6:

    B7:
        return Result();

    B8:
        return Result();

    B9:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B15;
        AreaUtility.IsLimitedArea(/* … */);
        if (w0 != 0) goto B16;
        goto B19;

    B15:
        UnresolvedCall();
        AreaUtility.IsLimitedArea(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 == 0) goto B7;

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private static bool IsCautionTargetResource(UserResource resource, HashSet<int> duplicatedMusicVocalIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        _ = UserResource.ResourceType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B6;
        if (x19 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool IsCurrentModeSwitchFlow(CancellationTokenSource flowCts)
    {
        // cmp x8, x1
        return Result();
    }

    private bool IsCurrentModeSwitchFlowToken(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = System.Threading.CancellationTokenSource.Token;
        if (w9 == 0) goto B6;
        TailCall(System.Threading.CancellationToken.op_Equality);

    B5:
        return Result();

    B6:
        UnresolvedCall();
        TailCall(System.Threading.CancellationToken.op_Equality);
    }

    private static bool IsDuplicatedAutoExchangeVocal(int appearanceCount, int musicVocalId, HashSet<int> obtainedMusicVocalIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.GT) goto B5;
        if (x19 == 0) goto B6;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool IsEffectLoaded(bool loaded)
    {
        return Result();
    }

    private static bool IsHomeCoveredByLoadingOrFade()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.get_IsPlayFading);

    B12:
        UnresolvedCall();
    }

    private bool IsMemberIllustPreferred(ApplicationLocalSettings settings, object stackObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        HomeMemberIllustConstants.IsHomeMemberIllustPublished(/* … */);
        if (w0 == 0) goto B7;
        if (x19 == 0) goto B5;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B8;

    B5:
        if (x20 == 0) goto B10;
        return Result();

    B7:
        return Result();

    B8:
        // cmp x8, x9
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        // cmp w8, #1
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private bool IsTargetArchivedMissionBadge(UserMissionStatus mission)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B29;
        _ = UserMissionStatus.MissionStatus;
        if (w0 == 0) goto B6;

    B4:

    B5:
        return Result();

    B6:
        _ = UserMissionStatus.MissionType;
        // cmp w0, #8
        if (ArmCondition.HI) goto B17;
        // tst w8, w9
        if (ArmCondition.EQ) goto B9;
        return Result();

    B9:
        // tst w8, w9
        if (ArmCondition.NE) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterEventMission(/* … */);
        if (x0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B5;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        TimeUtility.IsPassedCurrentTime(/* … */);
        return Result();

    B17:
        _ = UserMissionStatus.MissionType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B19:
        if (w8 == 0) goto B27;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);
        goto B4;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B29:
        UnresolvedCall();
    }

    private bool IsTargetShowReleaseTopicType(MasterTopic topic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        TailCall(System.String.op_Equality);

    B8:
        UnresolvedCall();
    }

    private UniTask LoadIllustAndEnterModeAsync(CancellationToken ct)
    {
        // Async MoveNext: 4304 bytes, 282 blocks, 109 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.HomeMemberIllustEnterPreparer.LoadCurrentIllustWithLimitAsync x1
        // Async call: Sekai.HomeMemberIllustEnterPreparer.TryStartMovieWithLimitAsync x1
        // Async call: Sekai.HomeMemberIllustView.EnsureIllustVisible x2
        // Async call: Sekai.HomeMemberIllustView.HasHeldMemorialMovieForCurrentSlot x1
        // Async call: Sekai.HomeMemberIllustView.HideIllust x1
        // Async call: Sekai.HomeMemberIllustView.PlayCutInAsync x1
        // Async call: Sekai.HomeMemberIllustView.ResumeHeldMemorialMovie x1
        // Async call: Sekai.HomeMemberIllustView.SetContentAlpha x1
        // Async call: Sekai.ScreenLayerHome.ApplyDisplayMode x1
        // Async call: Sekai.ScreenLayerHome.CloseEnterLoadingCoverAsync x1
        // Async call: Sekai.ScreenLayerHome.FadeOutModeEffectAsync x1
        // Async call: Sekai.ScreenLayerHome.FallBackToAreaOnEnter x1
        // Async call: Sekai.ScreenLayerHome.StartModeSwitchEffectAsync x1
        // Async call: Sekai.ScreenLayerHome.WaitWhileMemberIllustEnterFocusOnHoldAsync x1
        // Async call: Sekai.ScreenLayerHome.get_EnterPreparer x2
        // Async call: Sekai.ScreenManager.EnableRenderArea x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Generated implementations: 2, 4316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask LoadIllustAndSwitchModeAsync(CancellationToken ct)
    {
        // Async MoveNext: 5404 bytes, 351 blocks, 136 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.HomeMemberIllustView.EnsureIllustVisible x1
        // Async call: Sekai.HomeMemberIllustView.FadeContentAlphaAsync x1
        // Async call: Sekai.HomeMemberIllustView.HideIllust x1
        // Async call: Sekai.HomeMemberIllustView.LoadCurrentIllustAsync x1
        // Async call: Sekai.HomeMemberIllustView.PlayCutInAsync x1
        // Async call: Sekai.HomeMemberIllustView.PreloadMemorialMovieAsync x1
        // Async call: Sekai.HomeMemberIllustView.PrepareCutIn x1
        // Async call: Sekai.HomeMemberIllustView.ResumeHeldMemorialMovie x1
        // Async call: Sekai.HomeMemberIllustView.SetContentAlpha x1
        // Async call: Sekai.HomeMemberIllustView.StartMemorialMovieImmediateAsync x1
        // Async call: Sekai.HomeMemberIllustView.StopMemorialMovieAsync x1
        // Async call: Sekai.HomeMemberIllustView.get_IsMemorialMovieHeld x1
        // Async call: Sekai.ScreenLayerHome.ApplyDisplayMode x1
        // Async call: Sekai.ScreenLayerHome.FadeOutModeEffectAsync x1
        // Async call: Sekai.ScreenLayerHome.StartModeSwitchEffectAsync x1
        // Async call: Sekai.ScreenLayerHome.WaitWhileMemberIllustEnterFocusOnHoldAsync x1
        // Async call: Sekai.ScreenManager.EnableRenderArea x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 2, 5416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B47:
        if (x0 != 0) goto B52;
        goto B51;

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B50:
        UnresolvedCall();
        if (x0 != 0) goto B52;

    B51:
        UnresolvedCall();
        CallConstructor<HomeMemberIllustEnterPreparer>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B39;

    B52:
        HomeMemberIllustEnterPreparer.BeginBoot(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B54:
        CP.GameObjectUtility.OrNull<object>(/* … */);
        if (x0 == 0) goto B56;

    B55:
        HomeMemberIllustView.ReturnFromParking(/* … */);

    B56:
        if ((w20 & (1UL << 0)) == 0) goto B63;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B41;
        goto B39;

    B58:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B61:
        UnresolvedCall();
        CP.GameObjectUtility.OrNull<object>(/* … */);
        if (x0 != 0) goto B55;
        goto B56;

    B63:
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;

    B41:
        ScreenManager.HideBackground(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B14;
        // cmp w12, w11
        if (ArmCondition.LO) goto B14;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B37;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.FadeOut(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        UnresolvedCall();

    B20:
        if (w8 == 0) goto B23;
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B24;
        goto B65;

    B23:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B65;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B65;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        UserDataManager.GetCharacterMissionAll(/* … */);
        if (x0 == 0) goto B65;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B65;
        ScreenLayerInsertNoti.UpdateCharacterMissionData(/* … */);

    B65:
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B39;
        FriendInviteNoticeMonitor.Run(/* … */);
        return;

    B37:
        UnresolvedCall();
        if (x8 != 0) goto B15;
        goto B20;

    B39:
        UnresolvedCall();
    }

    private void OnCatchInvite()
    {
        InvitationUtility.GetReceivedCount(/* … */);
        if (x20 == 0) goto B5;
        // cmp w0, #0
        UnityEngine.GameObject.SetActive(/* … */);
        _ = ScreenLayerHome.IsFirstViewContentFinished;
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerInsertNoti.ExecuteFriendInviteNoitce);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnChangeAreaStart()
    {
        if (x0 == 0) goto B3;
        HomeAreaInfo.FadeOut(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.HomeMissionNoti.FadeOut);

    B3:
        UnresolvedCall();
    }

    public void OnClickFriend()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void OnClickFriendInvite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void OnClickGacha()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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

    public void OnClickJoinMysekai()
    {
        // Generated implementations: 3, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerHome.SetEnableCharacterTap(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UserInformationModel.UserId;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.MysekaiUtility.JoinSelectMysekai(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        UnresolvedCall();
    }

    public void OnClickLive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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

    public void OnClickMember()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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

    private void OnClickMemberIllustSwitchButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B10;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B5:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();

    B9:
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B10:
        return;

    B11:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B20;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B15:
        if (x0 == 0) goto B21;
        HomeMemberIllustView.HasAnyDisplaySlot(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        goto B9;

    B20:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.DialogUtility.ShowCommon2ButtonDialog);

    B21:
        UnresolvedCall();
    }

    private void OnClickMemberIllustUiHideButton()
    {
        TailCall(Sekai.ScreenLayerHome.SetMemberIllustUiVisible);
    }

    public void OnClickMission()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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

    public void OnClickMittionNoti()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B5;
        if (w9 != 0) goto B6;
        TailCall(Sekai.ScreenLayerHome.TransitionToBeginnerMissionV1Type);

    B5:
        TailCall(Sekai.ScreenLayerHome.TransitionToBeginnerMissionV2Type);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnClickPlayStoryButton(int lastOpenedSpecialStoryCellViewDataId, int specialStoryId, UniTaskCompletionSource<MasterSpecialStoryEpisode> uniTaskCompletionSource)
    {
        // Generated implementations: 3, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B30;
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

    B30:
        UnresolvedCall();
        CallConstructor<ScreenLayerHome.<>c__DisplayClass300_0>(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B21;
        NewsUtility.ExistUnreads(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B33:
        HomeMemberIllustConstants.HasNewMemorialIllust(/* … */);

    B34:
        if (x21 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetPublishingMasterSpecialStoryEpisode(/* … */);
        if (x20 == 0) goto B17;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B21;
        TailCall(Sekai.ScreenManager.ShowConfirmPlayLoginStoryDialog);

    B15:
        if (x0 == 0) goto B21;
        TailCall(Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>.TrySetResult);

    B17:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        TailCall(Sekai.ScreenManager.ShowOutOfPeriodPlayLoginStoryDialog);

    B21:
        UnresolvedCall();
    }

    public void OnClickPresent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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

    public void OnClickStory()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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

    public void OnClickWorldMap()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = AreaController.IsChangingArea;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        AreaController.RefreshMemoryEffect(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B12:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B49;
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

    B49:
        if (x0 == 0) goto B51;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B51:
        HomeMemberIllustEnterLoadingCover.Release(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        CP.GameObjectUtility.OrNull<object>(/* … */);
        if (w8 == 0) goto B56;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B57;
        goto B2;

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B2;

    B57:
        if (x20 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnityEngine.Object.Destroy(/* … */);

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;
        if (x20 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x20 != 0) goto B12;
        goto B41;

    B11:
        UnresolvedCall();
        if (x20 == 0) goto B41;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B17;
        // cmp x9, x1
        if (ArmCondition.NE) goto B42;
        // cmp x9, x1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        if (x20 != 0) goto B18;
        goto B41;

    B17:
        UnresolvedCall();
        if (x20 == 0) goto B41;

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B20;
        // cmp x9, x1
        if (ArmCondition.NE) goto B42;

    B20:
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B44;
        FriendInviteNoticeMonitor.Stop(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B25;
        // cmp x9, x1
        if (ArmCondition.NE) goto B42;

    B25:
        UnresolvedCall();

    B44:
        if (w9 == 0) goto B46;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;
        goto B47;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B47;

    B30:
        if (x8 == 0) goto B41;
        if (x22 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B34;
        // cmp x9, x1
        if (ArmCondition.NE) goto B42;

    B34:
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (x22 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B38;
        // cmp x9, x1
        if (ArmCondition.NE) goto B42;

    B38:
        UnresolvedCall();

    B47:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B41;
        TailCall(Sekai.UserDataManager.remove_OnUpdateUserInvitation);

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
    }

    private APIErrorHandleActionAssign OnErrorPostUserStoryAPI(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0x193
        if (ArmCondition.NE) goto B9;
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B11;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B9:
        return Result();

    B11:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        HomeMissionNoti.SetDefaultPosition(/* … */);
        if (x0 == 0) goto B12;
        MultiBalloonView.DeleteAllBalloon(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B12;
        MultiBalloonView.DeleteAllBalloon(/* … */);

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.FriendInviteNoticeMonitor.Stop);

    B12:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B16;

    B14:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B16:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B10;
        TailCall(Sekai.MultiBalloonView.DeleteAllBalloon);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnFinishMissionAPI(APICore<UserMissionReceiveRequest, UserMissionReceiveResponse> apiCore)
    {
        // Generated implementations: 1, 120 bytes total.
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
        if (x20 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (w8 == 0) goto B21;
        if (x1 != 0) goto B23;
        goto B11;

    B9:
        return;

    B21:
        UnresolvedCall();
        if (x1 != 0) goto B23;

    B11:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        TailCall(Sekai.ReceivedEventMissionRewardsSubWindowDialog.Setup);

    B19:
        UnresolvedCall();
    }

    private void OnFinishOverlayNotice()
    {
        MissionUtility.HasBeginnerMissions(/* … */);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B6;
        _ = ScreenLayerInsertNoti.ShowAnyNotice;
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.HomeMissionNoti.FadeIn);

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if (x0 == 0) goto B2;
        HomeBannerList.Resume(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void OnFinishTutorialEndApi()
    {
        // Generated implementations: 1, 512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        if (w8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<PutUserHomeRefreshAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x8 == 0) goto B32;
        _ = TutorialManager.IsTutorial;
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        ScreenLayerHome.ShowUICover(/* … */);

    B44:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (w9 == 0) goto B49;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B50;

    B46:
        if (w9 == 0) goto B52;

    B47:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B53;
        goto B55;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;

    B50:
        if (x0 == 0) goto B32;
        HomeMemberIllustView.SetSlotChangeLocked(/* … */);
        if (w9 != 0) goto B47;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B55;

    B53:
        HomeMemberIllustConstants.IsHomeMemberIllustPublished(/* … */);
        if (x20 == 0) goto B32;
        CardMemorialUnpublishedLayout.Apply(/* … */);

    B55:
        HomeMemberIllustConstants.RefreshHeaderMenuBadge(/* … */);
        if (x0 == 0) goto B32;
        HomeBannerList.Setup(/* … */);
        if (x0 == 0) goto B32;
        HomeBannerList.Pause(/* … */);
        ScreenLayerHome.SetAreaName(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.ActiveArea(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        AreaDataController.UpdateIconShops(/* … */);

    B19:
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        AreaController.HideMemoryEffect(/* … */);
        ScreenLayerHome.CheckExistNotices(/* … */);
        ScreenLayerHome.SetupTutorial(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B32;
        ScreenLayerHeader.HeaderSwap(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B58;
        ScreenLayerHome.DisposePreloadedMemberIllustEnterResources(/* … */);
        HomeMemberIllustEnterLoadingCover.Release(/* … */);
        return;

    B58:
        if ((w8 & (1UL << 0)) == 0) goto B61;
        ScreenLayerHome.SetupHomeMemberIllust(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B62;
        goto B28;

    B61:
        // cmp x8, #0
        ScreenLayerHome.SetupHomeMemberIllust(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B62:
        HomeMemberIllustEnterLoadingCover.Release(/* … */);

    B28:
        ScreenLayerHome.CheckNeedRefreshArea(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B32:
        UnresolvedCall();
    }

    private void OnInstantiateArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LS) goto B8;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;

    B4:
        return;

    B8:
        ScreenLayerHome.SetEnableAreaObjectTap(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B9:
        ScreenLayerHome.RefreshMemberIllustAreaTalkBadge(/* … */);
        return;
    }

    public IEnumerator OnPrepareBeforeEnter(object stackObject)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x0 != 0) goto B9;
        goto B8;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (x0 != 0) goto B9;

    B8:
        UnresolvedCall();
        CallConstructor<HomeMemberIllustEnterPreparer>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B10;

    B9:
        HomeMemberIllustEnterPreparer.PrepareBeforeEnterAsync(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.ToCoroutine);

    B10:
        UnresolvedCall();
    }

    private void OnPressMemberIllust()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.ScreenLayerHome.ShowMemberIllustUiHideButtonTemporarily);

    B2:
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnStartOverlayNotice(ScreenLayerInsertNoti.StateType noticeType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.HomeMissionNoti.SetDefaultPosition);

    B5:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private UniTaskVoid OnWillExitAsync()
    {
        // Async MoveNext: 1296 bytes, 82 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.HomeMemberIllustView.CancelSwipeChangeAndWaitAsync x1
        // Async call: Sekai.ScreenLayerHome.OnWillExitImpl x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void OnWillExitImpl()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        HomeMemberIllustEnterLoadingCover.Release(/* … */);
        // cmp w8, #0
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B4:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.EnableRenderArea(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B17;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B12:
        if (x0 == 0) goto B18;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x0 == 0) goto B20;

    B14:
        HomeMemberIllustView.FadeOutAndStopMemorialMovieAsync(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);

    B17:
        ScreenLayerHome.CleanupMemberIllustEffect(/* … */);
        ScreenLayer.ScreenWillExitDone(/* … */);
        return;

    B18:
        if (w8 == 0) goto B21;
        _ = System.Threading.CancellationToken.None;
        if (x0 != 0) goto B14;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.None;
        if (x0 != 0) goto B14;
        goto B20;
    }

    private AppRatingDialog OpenAppReviewDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UserDataManager.GetUnreadTopics(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x19 == 0) goto B14;
        if (w8 == 0) goto B15;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UIUtility.ExecuteTopicAPI(/* … */);
        if (x20 == 0) goto B14;
        AppRatingDialog.SetUp(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void OpenAreaShop(MenuScreenType screenType, int shopId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<ScreenLayerHome.<ChangeScreen>d__289>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void OpenMemberIllustSetting()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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

    private NewsDialog OpenUnreadNews(UniTaskCompletionSource<MasterSpecialStoryEpisode> uniTaskCompletionSource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        NewsUtility.ExistUnreads(/* … */);
        if (w0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerHome.ShowNewsDialog);

    B5:
        return Result();
    }

    private void PlayCurrentAreaBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B4;
        TailCall(Sekai.OutGameController.PlayBgm);

    B4:
        UnresolvedCall();
    }

    private void PlayMemberIllustEffectOnSwipe(bool isLeftSwipe)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.EnableRenderArea(/* … */);

    B11:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.Token;
        UnresolvedCall();
        if (x0 != 0) goto B17;
        goto B26;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = System.Threading.CancellationToken.None;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B17:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    private UniTask PlayMemberIllustEffectOnSwipeAsync(bool isLeftSwipe, CancellationToken ct)
    {
        // Async MoveNext: 2364 bytes, 172 blocks, 72 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.HomeMemberIllustView.SetTopPriorityChild x1
        // Async call: Sekai.ScreenLayerHome.SpawnSlideEffectsAsync x1
        // Async call: Sekai.ScreenLayerHome.StopSlideEffects x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Async call: UnityEngine.ParticleSystem.Play x1
        // Async call: UnityEngine.ParticleSystem.Stop x1
        // Generated implementations: 2, 2376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayTopicDialog(List<MasterTopic> topicList, Action<bool> onFinish)
    {
        // Generated implementations: 11, 552 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B135;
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

    B135:
        UnresolvedCall();
        CallConstructor<ScreenLayerHome.<>c__DisplayClass223_0>(/* … */);
        if (x23 == 0) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B101;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B101;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B136;
        UnresolvedCall();

    B136:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B101;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B101;
        FacilityReleaseDialog.Setup(/* … */);
        UnresolvedCall();
        goto B139;

    B12:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B101;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B101;
        if (x21 == 0) goto B101;
        AreaController.BootSetupUserAreaList(/* … */);
        if (w8 != 0) goto B137;
        UnresolvedCall();

    B137:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B101;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B101;
        FacilityReleaseDialog.Setup(/* … */);
        UnresolvedCall();
        goto B139;

    B23:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B33;
        if (w8 != 0) goto B138;
        UnresolvedCall();

    B138:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B101;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B101;
        FacilityReleaseDialog.Setup(/* … */);
        UnresolvedCall();

    B139:
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B140:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UIUtility.ExecuteTopicAPI(/* … */);
        if (x0 == 0) goto B101;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B52;

    B33:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B143;
        UnresolvedCall();
        CallConstructor<ScreenLayerHome.<>c__DisplayClass223_1>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B101;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B101;
        MasterDataManager.GetMasterEventStoryEpisode(/* … */);
        if (x0 == 0) goto B54;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B101;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B55;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B101;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x26 == 0) goto B101;
        UnresolvedCall();
        if (x8 == 0) goto B56;
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #0x15
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        CallConstructor<ScreenLayerHome.<>c__DisplayClass223_2>(/* … */);
        if (x28 == 0) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B101;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B126;
        if (x9 == 0) goto B101;
        if (x9 == 0) goto B101;
        goto B80;

    B143:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B50;
        WorldBloomPairUtility.TryResolveUnlockPairStory(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x26 == 0) goto B101;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B150;
        UnresolvedCall();

    B150:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B152;
        System.Int32.ToString(/* … */);
        goto B57;

    B50:
        if (x8 == 0) goto B52;
        CallIndirect(x9);

    B52:
        return;

    B53:
        System.Int32.ToString(/* … */);
        goto B57;

    B54:
        System.Int32.ToString(/* … */);
        goto B57;

    B55:
        System.Int32.ToString(/* … */);
        goto B57;

    B152:
        if (x23 == 0) goto B101;
        StoryUnlockDialog.Setup(/* … */);
        goto B140;

    B56:
        System.Int32.ToString(/* … */);

    B57:
        System.String.Concat(/* … */);

    B58:
        UnresolvedCall();
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        CP.LogUtility.LogError(/* … */);

    B61:
        if (x0 == 0) goto B101;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        ScreenLayerHome.PlayTopicDialog(/* … */);
        goto B52;

    B63:
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #0x17
        if (ArmCondition.NE) goto B67;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B101;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B118;
        UnresolvedCall();

    B118:
        if (x26 != 0) goto B121;
        if (w10 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B121:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B99;
        if (x9 == 0) goto B101;
        goto B80;

    B67:
        if (x8 == 0) goto B101;

    B80:
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if (x0 == 0) goto B101;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B89;
        WorldBloomChapterUtility.GetChapterEpisodeTitle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        goto B93;

    B126:
        if (x9 == 0) goto B101;
        if (x8 == 0) goto B101;
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        goto B58;

    B89:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:

    B93:
        WordingManager.GetFormat(/* … */);
        if (w8 != 0) goto B128;
        UnresolvedCall();

    B128:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B101;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B101;
        StoryUnlockDialog.Setup(/* … */);
        goto B140;

    B99:
        if (x8 == 0) goto B101;
        System.Int32.ToString(/* … */);
        goto B57;

    B101:
        UnresolvedCall();
    }

    internal UniTask PredownloadMemberIllustEffectBundleAsync(CancellationToken ct)
    {
        // Async MoveNext: 1296 bytes, 68 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PreloadMemberIllustEnterResourcesAsync(CancellationToken ct)
    {
        // Async MoveNext: 1124 bytes, 75 blocks, 30 conditional branches.
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.HomeMemberIllustEnterPreparer.PreloadEnterAssetsAsync x1
        // Async call: Sekai.HomeMemberIllustView.RefreshDisplaySlots x1
        // Async call: Sekai.ScreenLayerHome.CanShowMemberIllust x1
        // Async call: Sekai.ScreenLayerHome.get_EnterPreparer x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ProgressTutorialNavigation(TutorialManager.NavigatinType navigatin)
    {
        // Generated implementations: 6, 348 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B53;
        if ((w8 & (1UL << 0)) == 0) goto B54;

    B48:
        // cmp w20, #1
        if (ArmCondition.GT) goto B55;

    B49:
        if (w20 == 0) goto B58;
        // cmp w20, #1
        if (ArmCondition.NE) goto B44;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B63;
        if (x1 != 0) goto B65;
        goto B26;

    B53:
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
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B54:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LE) goto B49;

    B55:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #3
        if (ArmCondition.NE) goto B44;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        TutorialManager.DestroyTutorialCursor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B45;
        TutorialManager.ChangeStatus(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        TailCall(AdjustManager.TrackEvent);

    B58:
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B66;
        if (x1 != 0) goto B68;
        goto B32;

    B11:
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B69;
        if (x1 != 0) goto B71;
        goto B38;

    B63:
        UnresolvedCall();
        if (x1 != 0) goto B65;

    B26:
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B65:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B43;

    B66:
        UnresolvedCall();
        if (x1 != 0) goto B68;

    B32:
        if (w9 != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B68:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B43;

    B69:
        UnresolvedCall();
        if (x1 != 0) goto B71;

    B38:
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B71:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);

    B43:
        TutorialUtility.ShowTutorialGuideByNavigationType(/* … */);

    B44:
        return;

    B45:
        UnresolvedCall();
    }

    private UniTask ReceiveRewardProcess(MasterEvent masterEvent, int[] ids, int eventMissionSelectableRewardId)
    {
        // Async MoveNext: 1076 bytes, 69 blocks, 28 conditional branches.
        // Async call: Sekai.ScreenLayerHome.ExecuteEventMissionApi x1
        // Async call: Sekai.ScreenLayerHome.ShowRewardExpiredDialog x1
        // Async call: Sekai.TimeUtility.IsWithinCurrentTime x1
        // Generated implementations: 2, 1088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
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

    private UniTask ReceiveVirtualLiveTotalCheerPointSurplusReward()
    {
        // Async MoveNext: 2568 bytes, 123 blocks, 46 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x3
        // Async call: Sekai.HomeUtility.GetUserHomeRefreshRequestAsync x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 6, 2732 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RecoverFromInterruptedModeSwitch()
    {
        // Generated implementations: 3, 836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScreenLayerHome.<RecoverFromInterruptedModeSwitch>g__SafeStep|176_0(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScreenLayerHome.<RecoverFromInterruptedModeSwitch>g__SafeStep|176_0(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerHome.<RecoverFromInterruptedModeSwitch>g__SafeStep|176_0);
    }

    private UniTask ReflectWebPayments()
    {
        // Async MoveNext: 2196 bytes, 134 blocks, 54 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Purchase.PurchaseManager.SetEnableColorfulPassExpiredCheck x1
        // Async call: Sekai.Purchase.PurchaseManager.SetEnableMysekaiColorfulPassExpiredCheck x1
        // Async call: Sekai.ScreenLayerHome.ExecuteWebPaymentReflectionAPI x1
        // Async call: Sekai.ScreenLayerHome.ShowWebPaymentReflectionResult x1
        // Async call: Sekai.ScreenLayerHome.ShowWebPaymentTermProductReflectionResult x1
        // Generated implementations: 2, 2208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RefreshMemberIllustAreaTalkBadge()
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
        ScreenLayerHome.HasAnyUnreadActionSet(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private void Refund()
    {
        // Async MoveNext: 1128 bytes, 63 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Purchase.PurchaseManager.Refund x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void ReleaseMemberIllustEnterFocusHold()
    {
        return;
    }

    private void ReleaseModeSwitchFlowState()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x0 == 0) goto B13;
        HomeMemberIllustView.SetSlotChangeLocked(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.EnableTapScreen(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void ReturnTitleDialog()
    {
        // Generated implementations: 1, 88 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    private UniTask RunModeSwitchFlowAsync(Func<CancellationToken, UniTask> flow, ScreenLayerHome.HomeDisplayMode targetMode)
    {
        // Async MoveNext: 2028 bytes, 139 blocks, 51 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.HomeMemberIllustView.SetSlotChangeLocked x1
        // Async call: Sekai.ScreenLayerHome.IsCurrentModeSwitchFlow x2
        // Async call: Sekai.ScreenLayerHome.RecoverFromInterruptedModeSwitch x2
        // Async call: Sekai.ScreenLayerHome.get_MemberIllustView x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 2040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetAreaName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AreaUtility.GetAreaName(/* … */);
        if (x19 == 0) goto B11;
        TailCall(Sekai.HomeAreaInfo.SetAreaName);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetEnableAreaObjectTap(bool isEnable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.AreaDataController.SetEnableTapEvent);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetEnableCharacterTap(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        goto B7;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetMemberIllustUiVisible(bool visible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerHome.EnsureMemberIllustUiCanvasGroups(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B4:
        ScreenLayerHome.UpdateMemberIllustUiHideButton(/* … */);
        if (w19 == 0) goto B11;

    B5:
        TailCall(Sekai.HeaderUtility.ShowHeader);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B7:
        if (x0 == 0) goto B12;
        // cmp w19, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        ScreenLayerHome.UpdateMemberIllustUiHideButton(/* … */);
        if (w19 != 0) goto B5;

    B11:
        TailCall(Sekai.HeaderUtility.HideHeader);

    B12:
        UnresolvedCall();
    }

    private UniTask SetupAppealBalloonAsync()
    {
        // Async MoveNext: 792 bytes, 40 blocks, 14 conditional branches.
        // Async call: Sekai.ScreenLayerHome.TrySetupVirtualLiveIntroduction x1
        // Async call: Sekai.ScreenLayerHome.TryShowGachaAppealBalloon x1
        // Async call: Sekai.ScreenLayerHome.TryShowMysekaiAppealBalloon x1
        // Generated implementations: 2, 804 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupHomeBanner()
    {
        if (x0 == 0) goto B3;
        HomeBannerList.Setup(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.HomeBannerList.Pause);

    B3:
        UnresolvedCall();
    }

    private void SetupHomeMemberIllust()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        if (w8 == 0) goto B11;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B7:
        ScreenLayerHome.CreateHomeMemberIllustView(/* … */);
        if (w8 == 0) goto B13;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B9:
        return;

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        ScreenLayerHome.CreateHomeMemberIllustView(/* … */);
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B14:
        if (x0 == 0) goto B22;
        HomeMemberIllustView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        ScreenLayerHome.ShouldEnterMemberIllustMode(/* … */);
        if (w0 == 0) goto B20;
        ScreenLayerHome.SkipAlphaInStartAnimation(/* … */);
        ScreenLayerHome.SwitchToMemberIllustMode(/* … */);
        goto B21;

    B20:
        ScreenLayerHome.DisposePreloadedMemberIllustEnterResources(/* … */);
        ScreenLayerHome.ApplyDisplayMode(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private void SetupMissionNoti()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        UserDataManager.GetBeginnerMissionBehaviorType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B41;
        if (w0 != 0) goto B42;
        MissionUtility.HasBeginnerMissions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;

    B10:
        MissionUtility.GetUserBeginnerMissions(/* … */);
        if (x0 == 0) goto B31;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B31;
        if (x0 == 0) goto B38;
        HomeMissionNoti.SetMission(/* … */);
        if (x23 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B46;

    B41:
        MissionUtility.HasBeginnerMissionV2s(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B42:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        TailCall(UnityEngine.GameObject.SetActive);

    B44:

    B45:

    B18:
        // cmp w24, w8
        if (ArmCondition.GE) goto B34;

    B46:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B18;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B38;
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B50;
        if (x26 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;

    B28:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x8 == 0) goto B38;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        // cmp x27, x8
        if (ArmCondition.LT) goto B28;
        goto B44;

    B50:
        if (x8 == 0) goto B38;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        goto B18;

    B31:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B37;

    B34:
        if (x0 == 0) goto B38;
        HomeMissionNoti.SetDefaultPosition(/* … */);
        if (x0 == 0) goto B38;
        HomeMissionNoti.SetCallBack(/* … */);

    B37:
        return;

    B38:
        UnresolvedCall();
    }

    public void SetupTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = TutorialManager.IsTutorial;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B16;
        ScreenLayerHome.HideUICover(/* … */);
        if (x0 == 0) goto B17;
        HomeMissionNoti.SetFinalPosition(/* … */);
        TailCall(Sekai.ScreenLayerHome.ProgressTutorialNavigation);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x21 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    internal bool ShouldEnterMemberIllustMode(ApplicationLocalSettings settings)
    {
        TailCall(Sekai.ScreenLayerHome.ShouldEnterMemberIllustMode);
    }

    internal bool ShouldEnterMemberIllustMode(ApplicationLocalSettings settings, object stackObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        HomeMemberIllustConstants.IsHomeMemberIllustPublished(/* … */);
        if (w0 == 0) goto B8;
        if (x20 == 0) goto B5;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B17;

    B5:
        if (x21 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if ((w20 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B13:
        return Result();

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B15:
        if (x0 == 0) goto B20;
        TailCall(Sekai.HomeMemberIllustView.HasAnyDisplaySlot);

    B17:
        // cmp x8, x9
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        // cmp w8, #1
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    private bool ShouldHoldMemberIllustEnterFocus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        // cmp x8, #0
        return Result();
    }

    private bool ShouldRestoreViewOnEnterEffectInterrupted(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = System.Threading.CancellationTokenSource.Token;
        if (w9 == 0) goto B7;
        System.Threading.CancellationToken.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B5:
        // cmp w8, #1

    B6:
        return Result();

    B7:
        UnresolvedCall();
        System.Threading.CancellationToken.op_Equality(/* … */);
        if (w0 != 0) goto B5;
        goto B6;
    }

    private static bool ShouldWaitForAreaHomeRefreshAPI(ScreenLayerArea area)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        return Result();

    B11:
        if (x19 == 0) goto B15;
        if (x8 == 0) goto B14;
        return Result();

    B14:
        // cmp w8, #1
        return Result();

    B15:
        UnresolvedCall();
    }

    private void ShowBondRankRewardDialogIfNeeded()
    {
        // Generated implementations: 1, 92 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        if (x22 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B11;

    B9:
        if (ArmCondition.GE) goto B38;

    B10:
        // cmp x23, x8
        if (ArmCondition.GE) goto B25;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterBondReward(/* … */);
        if (x0 == 0) goto B37;
        _ = MasterBondsReward.GetBondsRewardType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x19 == 0) goto B37;
        UnresolvedCall();
        goto B10;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x26 == 0) goto B37;
        // cmp w8, #1
        if (x19 == 0) goto B9;
        if (ArmCondition.LT) goto B10;

    B43:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B43;
        goto B10;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B31;
        if (x22 == 0) goto B32;

    B29:
        if (x20 != 0) goto B35;
        goto B37;

    B31:
        UnresolvedCall();
        if (x22 != 0) goto B29;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B37;

    B35:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B37;
        TailCall(Sekai.CommonRewardVerticalListDialog.Setup);

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
    }

    private UniTask ShowBonusMissionSelectableRewardDialog(KeyValuePair<Tuple<string, int>, UserMissionStatus>[] achievedUserMissions)
    {
        // Async MoveNext: 2992 bytes, 193 blocks, 74 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.BonusMissionRewardSelectDialog.Setup x1
        // Async call: Sekai.MasterDataManager.GetMasterEvent x1
        // Async call: Sekai.MasterDataManager.GetMasterEventMission x1
        // Async call: Sekai.MasterEventMissionModel.get_EventId x1
        // Async call: Sekai.MasterEventMissionModel.get_Id x1
        // Async call: Sekai.MasterEventMissionModel.get_IsCompleteSelectableReward x1
        // Async call: Sekai.MasterEventMissionModel.get_IsExist x1
        // Async call: Sekai.MasterEventMissionSelectableRewardModel.get_Id x1
        // Async call: Sekai.MissionUtility.GetEventMissionViewData x1
        // Async call: Sekai.ScreenLayerHome.ReceiveRewardProcess x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.TimeUtility.IsWithinCurrentTime x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 3060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowBonusMissionUnclaimedRewardDialogs()
    {
        // Async MoveNext: 1768 bytes, 110 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.ScreenLayerHome.GetCompleteBonusMissions x1
        // Async call: Sekai.ScreenLayerHome.ShowBonusMissionSelectableRewardDialog x1
        // Async call: Sekai.ScreenLayerHome.ShowReceivedEventMissionRewardsSubWindowDialog x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 1816 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowCanEntryOfflineEventDialog()
    {
        // Async MoveNext: 2328 bytes, 131 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Common1ButtonDialog.SetMessageBodyText x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.Service.TargetOfflineEventService..ctor x1
        // Async call: Sekai.Service.TargetOfflineEventService.GetNeedDisplayOfflineEvents x1
        // Async call: Sekai.WordingManager.GetFormat x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 2428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> ShowCustomMusicScoreBanInfoDialogsAsync()
    {
        // Async MoveNext: 1128 bytes, 60 blocks, 21 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.ScreenLayerHome.TryReadCustomMusicScoreBanInfoAsync x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowEverydayPassAlert(Action<bool> onFinish)
    {
        // Generated implementations: 2, 272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<ScreenLayerHome.<>c__DisplayClass296_0>(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = ScreenLayerHome.shouldShowMysekaiColorfulPassExpireDialog;
        if (w0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        Purchase.PurchaseManager.ShowMysekaiColorfulPassAlertDialog(/* … */);
        goto B7;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        Purchase.PurchaseManager.ShouldCheckColorfulPassExpired(/* … */);
        if (w0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B26;
        _ = UserColorfulPassV2.HasColorfulPass;
        if ((w0 & (1UL << 0)) == 0) goto B30;

    B16:
        _ = ScreenLayerHome.shouldShowMysekaiColorfulPassExpireDialog;
        if (w0 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        Purchase.PurchaseManager.ShowMysekaiColorfulPassAlertDialog(/* … */);
        goto B21;

    B19:
        if (x8 == 0) goto B21;
        CallIndirect(x9);

    B21:
        return;

    B22:
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        return;

    B7:
        return;

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B26;
        TailCall(Sekai.Purchase.PurchaseManager.ShowColorfulPassAlertDialog);

    B26:
        UnresolvedCall();
    }

    private void ShowGachaCeilItems(Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        if (x19 == 0) goto B25;
        TailJumpIndirect(x2);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.CreateChainDialogPlayer(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B24;
        goto B12;

    B11:
        if (x8 == 0) goto B25;

    B12:
        // cmp x23, x8
        if (ArmCondition.GE) goto B21;
        ChainDialogPlayer.Chain1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B17:
        if (x8 == 0) goto B25;
        // cmp x23, x9
        if (ArmCondition.HS) goto B23;
        if (x22 == 0) goto B25;
        GachaItemConvertDialog.Setup(/* … */);
        goto B11;

    B21:
        UnresolvedCall();
        if (x21 == 0) goto B25;
        TailCall(Sekai.ChainDialogPlayer.Play);

    B23:
        UnresolvedCall();

    B24:
        // cmp w8, #0
        if (ArmCondition.LE) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask ShowHomeContents()
    {
        // Async MoveNext: 14628 bytes, 899 blocks, 345 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x7
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.AreaUtility.CheckDisplayTimeLineType x1
        // Async call: Sekai.AreaUtility.IsLimitedArea x1
        // Async call: Sekai.AreaUtility.get_BootAreaId x3
        // Async call: Sekai.HomeCardMemorialNotificationPresenter..ctor x1
        // Async call: Sekai.HomeCardMemorialNotificationPresenter.ShowNotificationDialogAsync x1
        // Async call: Sekai.MasterAreaModel..ctor x1
        // Async call: Sekai.MasterAreaModel.get_EndAt x1
        // Async call: Sekai.MasterAreaModel.get_Id x1
        // Async call: Sekai.MasterAreaModel.get_StartAt x1
        // Async call: Sekai.MasterDataManager.GetMasterArea x1
        // Async call: Sekai.MoveExchangeLayerButton.Setup x1
        // Async call: Sekai.NewsUtility.UpdateAsync x1
        // Async call: Sekai.ScreenLayerHome.ChangeArea x1
        // Async call: Sekai.ScreenLayerHome.CheckExistHomeRefresh x1
        // Async call: Sekai.ScreenLayerHome.CheckInheritLimitWarning x1
        // Async call: Sekai.ScreenLayerHome.CheckInheritTokenComplete x1
        // Async call: Sekai.ScreenLayerHome.CheckReReflectProduct x1
        // Async call: Sekai.ScreenLayerHome.ExecuteAutoSelectPanelMission x1
        // Async call: Sekai.ScreenLayerHome.HideUICover x1
        // Async call: Sekai.ScreenLayerHome.HomeStartPostProcess x1
        // Async call: Sekai.ScreenLayerHome.ReceiveVirtualLiveTotalCheerPointSurplusReward x1
        // Async call: Sekai.ScreenLayerHome.ReleaseMemberIllustEnterFocusHold x1
        // Async call: Sekai.ScreenLayerHome.SetupMissionNoti x1
        // Async call: Sekai.ScreenLayerHome.ShowBonusMissionUnclaimedRewardDialogs x1
        // Async call: Sekai.ScreenLayerHome.ShowCanEntryOfflineEventDialog x1
        // Async call: Sekai.ScreenLayerHome.ShowEverydayPassAlert x1
        // Async call: Sekai.ScreenLayerHome.ShowGachaCeilItems x1
        // Async call: Sekai.ScreenLayerHome.ShowLoginBonus x1
        // Async call: Sekai.ScreenLayerHome.ShowReceivedFriendInvitationCampaignMissionRewardDialog x1
        // Async call: Sekai.ScreenLayerHome.ShowReleaseDialog x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.ShowStampCardLayerButton.Setup x1
        // Async call: Sekai.TimeUtility.IsWithinCurrentTime x1
        // Async call: Sekai.VirtualLiveUtility.CheckFinishedStreamingLiveReward x1
        // Async call: Sekai.VirtualLiveUtility.CheckFinishedVirtualLiveReward x1
        // Async call: Sekai.VirtualLiveUtility.ShowLatestLiveRewardDialog x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.Action..ctor x6
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x7
        // Async call: System.Object..ctor x2
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 17, 15208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowLoginBonus()
    {
        // Async MoveNext: 3308 bytes, 212 blocks, 78 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AreaController.get_IsChangingArea x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x3
        // Async call: Sekai.HomeAreaInfo.FadeIn x2
        // Async call: Sekai.HomeScreenLoginStory.CreateHomeScreenLoginStories x1
        // Async call: Sekai.ScreenLayerHeader.ShowPlayerInfo x1
        // Async call: Sekai.ScreenLayerHeader.ShowScreen x1
        // Async call: Sekai.ScreenLayerHome.HideUICover x1
        // Async call: Sekai.ScreenLayerHome.PlayCurrentAreaBGM x1
        // Async call: Sekai.ScreenLayerHome.ShowLoginStories x1
        // Async call: Sekai.ScreenLayerHome.ShowLoginStoryRewards x1
        // Async call: Sekai.ScreenLayerLoginBonusPlayer.Play x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.ReleaseLoadingScreen x2
        // Async call: Sekai.ScreenManager.get_Instance x5
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 3, 3348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<UserResource[]> ShowLoginStories(HomeScreenLoginStory[] loginStories)
    {
        // Async MoveNext: 1972 bytes, 106 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.ScreenLayerHome.ShowLoginStory x1
        // Async call: Sekai.ScreenLayerHome.ShowUICover x1
        // Async call: Sekai.SoundManager.StopBGM x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 2104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<UserResource[]> ShowLoginStory(MasterSpecialStoryEpisode specialStoryEpisode, bool isReplayEpisode, Action onFinishLoginStory)
    {
        // Async MoveNext: 7196 bytes, 492 blocks, 181 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x4
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.APIManager.WaitAllAPIFinished x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x2
        // Async call: Sekai.AreaController.ChangeArea x1
        // Async call: Sekai.AreaController.ChooseActionSetAreaRandom x1
        // Async call: Sekai.AreaController.PauseWorld x1
        // Async call: Sekai.AreaController.RefreshActionSet x1
        // Async call: Sekai.AreaController.SetActive x2
        // Async call: Sekai.AreaDataController.DeactiveIconObjects x1
        // Async call: Sekai.AreaDataController.SetEnableTapEvent x1
        // Async call: Sekai.AreaTalkBalloonController.HidePause x1
        // Async call: Sekai.AreaUtility.CheckDisplayTimeLineType x1
        // Async call: Sekai.Extensions.ApplicationLocalSettingsExtensions.SaveToStorage x1
        // Async call: Sekai.LiveTransitioner.Finish x1
        // Async call: Sekai.MasterArea.get_DisplayTimelineType x1
        // Async call: Sekai.MasterDataManager.GetMasterArea x1
        // Async call: Sekai.MasterSpecialStoryEpisode.get_SpecialStoryEpisodeType x2
        // Async call: Sekai.PostUserStoryAPI..ctor x1
        // Async call: Sekai.ScreenLayerHome.ChangeArea x1
        // Async call: Sekai.ScreenLayerHome.DisableAreaOperation x1
        // Async call: Sekai.ScreenLayerHome.EnableAreaOperation x1
        // Async call: Sekai.ScreenLayerHome.HideUICover x2
        // Async call: Sekai.ScreenLayerScenario.SetupScenario x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x2
        // Async call: Sekai.ScreenManager.EnableTapScreen x2
        // Async call: Sekai.ScreenManager.FadeOutLayer x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.HideBackground x1
        // Async call: Sekai.ScreenManager.get_Instance x8
        // Async call: System.Action..ctor x4
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x5
        // Async call: System.Object..ctor x3
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 12, 8432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowLoginStoryRewards(UserResource[] obtainedResources)
    {
        // Async MoveNext: 1260 bytes, 70 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenLayerHome.<>c__DisplayClass261_0..ctor x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 1292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowMemberIllustUiHideButtonTemporarily()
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
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.Append);
    }

    public void ShowMissionNoti()
    {
        MissionUtility.HasBeginnerMissions(/* … */);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B6;
        _ = ScreenLayerInsertNoti.ShowAnyNotice;
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.HomeMissionNoti.FadeIn);

    B6:
        UnresolvedCall();
    }

    private NewsDialog ShowNewsDialog(int lastOpenedSpecialStoryCellViewDataId, UniTaskCompletionSource<MasterSpecialStoryEpisode> uniTaskCompletionSource)
    {
        // Generated implementations: 2, 256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<ScreenLayerHome.<>c__DisplayClass301_0>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        _ = NewsUtility.ValidateData;
        if (x21 == 0) goto B8;
        NewsDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    private UniTask<MasterSpecialStoryEpisode> ShowNewsDialogAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        NewsUtility.ExistUnreads(/* … */);
        if (w0 == 0) goto B25;
        ScreenLayerHome.ShowNewsDialog(/* … */);
        if (w9 != 0) goto B26;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B7:
        if (x20 != 0) goto B27;
        goto B17;

    B25:
        if (w9 == 0) goto B24;

    B26:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B14:
        if (x20 == 0) goto B17;
        Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>.TrySetResult(/* … */);

    B27:
        TailCall(Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>.get_Task);

    B17:
        UnresolvedCall();
    }

    private ReceivedEventMissionRewardsSubWindowDialog ShowReceivedEventMissionRewardsSubWindowDialog()
    {
        // Generated implementations: 7, 1396 bytes total.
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B32;

    B4:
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
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x21 != 0) goto B18;
        goto B15;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x21 != 0) goto B24;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B30;
        ReceivedEventMissionRewardsSubWindowDialog.Setup(/* … */);

    B32:
        return Result();

    B30:
        UnresolvedCall();
    }

    private UniTask ShowReceivedFriendInvitationCampaignMissionRewardDialog()
    {
        // Async MoveNext: 2196 bytes, 132 blocks, 51 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.FriendInviteRewardDialog.Setup x1
        // Async call: Sekai.FriendUtility.ExecuteForApprovalStatus x1
        // Async call: Sekai.ScreenLayerHome.<>c__DisplayClass213_0..ctor x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 2256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowReleaseDialog(Action<bool> onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UserDataManager.GetUnreadTopics(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerHome.PlayTopicDialog);

    B6:
        if (x19 == 0) goto B11;
        goto B10;

    B8:
        if (x19 == 0) goto B11;

    B10:
        CallIndirect(x8);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void ShowRewardExpiredDialog()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B10;
        Common1ButtonDialog.SetMessageBodyText(/* … */);
        TailCall(Sekai.DialogBase.DisableCloseExternalOnly);

    B10:
        UnresolvedCall();
    }

    private UniTask ShowSerialCodeCampaign()
    {
        // Async MoveNext: 3128 bytes, 196 blocks, 84 conditional branches.
        // Async call: Sekai.ScreenLayerHome.ShowSerialCodeCampaignObtainReward x1
        // Async call: Sekai.ScreenLayerHome.ShowSerialCodeCampaignStampRally x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x2
        // Generated implementations: 5, 3504 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowSerialCodeCampaignObtainReward(MasterSerialCodeCampaignModel[] campaignModels)
    {
        // Async MoveNext: 3296 bytes, 214 blocks, 89 conditional branches.
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterSerialCodeCampaignModel.get_Id x1
        // Async call: Sekai.SerialCodeCampaignUtility.ShowActionSetReleaseDialog x1
        // Async call: Sekai.SerialCodeCampaignUtility.ShowAreaReleaseDialog x1
        // Async call: Sekai.SerialCodeCampaignUtility.ShowCostume3DRewardDialog x1
        // Async call: Sekai.SerialCodeCampaignUtility.ShowRewardDialog x1
        // Async call: Sekai.Service.SerialCodeCampaignService..ctor x1
        // Async call: Sekai.Service.SerialCodeCampaignService.ExecuteReceiveAPI x1
        // Generated implementations: 2, 3308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowSerialCodeCampaignStampRally(MasterSerialCodeCampaignModel[] campaignModels)
    {
        // Async MoveNext: 3348 bytes, 201 blocks, 74 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AreaController.RefreshActionSet x1
        // Async call: Sekai.MasterSerialCodeCampaignModel.get_Id x1
        // Async call: Sekai.ScreenLayerHeader.HidePlayerInfo x1
        // Async call: Sekai.ScreenLayerHeader.HideScreen x1
        // Async call: Sekai.ScreenLayerHeader.ShowPlayerInfo x1
        // Async call: Sekai.ScreenLayerHeader.ShowScreen x1
        // Async call: Sekai.ScreenLayerHome.DisableAreaOperation x1
        // Async call: Sekai.ScreenLayerHome.EnableAreaOperation x1
        // Async call: Sekai.ScreenLayerHome.<>c__DisplayClass266_0..ctor x1
        // Async call: Sekai.ScreenLayerSerialCodeStampRally.WaitFinish x1
        // Async call: Sekai.ScreenLayerSerialCodeStampRallyBootData..ctor x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.RemoveScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 7, 3596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowTutorialNavigation()
    {
        ScreenLayerHome.HideUICover(/* … */);
        if (x0 == 0) goto B2;
        HomeMissionNoti.SetFinalPosition(/* … */);
        TailCall(Sekai.ScreenLayerHome.ProgressTutorialNavigation);

    B2:
        UnresolvedCall();
    }

    private void ShowTutorialScenarioReward()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.TutorialManager.ShowScenarioRewardDialog);

    B4:
        UnresolvedCall();
    }

    public void ShowUICover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B3:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Sekai.UIPartsFillCover.set_FillColor);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private UniTask ShowWebPaymentReflectionResult(MasterBillingShopItem[] reflectedItems)
    {
        // Async MoveNext: 2016 bytes, 121 blocks, 44 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ChainDialogPlayer.Chain1ButtonDialog<object> x1
        // Async call: Sekai.ChainDialogPlayer.ChainSubWindowDialog<object> x1
        // Async call: Sekai.ChainDialogPlayer.Play x1
        // Async call: Sekai.CommonVerticalTextListDialog.Setup x1
        // Async call: Sekai.ScreenLayerHeader.UpdatePlayerInfo x1
        // Async call: Sekai.ScreenLayerHome.CreateWebPurchaseListViewDataArray x1
        // Async call: Sekai.ScreenLayerHome.<>c__DisplayClass199_0..ctor x1
        // Async call: Sekai.ScreenManager.CreateChainDialogPlayer x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 5, 2060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowWebPaymentTermProductReflectDialog(ChainDialogPlayer chainDialogPlayer, IWebPaymentTermProduct product)
    {
        // Async MoveNext: 1616 bytes, 93 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ChainDialogPlayer.ChainSubWindowDialog<object> x1
        // Async call: Sekai.ChainDialogPlayer.Play x1
        // Async call: Sekai.ItemPurchasedSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenLayerHome.<>c__DisplayClass198_0..ctor x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Generated implementations: 4, 1648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowWebPaymentTermProductReflectionResult(IWebPaymentTermProduct[] reflectedTermProducts)
    {
        // Async MoveNext: 1376 bytes, 87 blocks, 35 conditional branches.
        // Async call: Sekai.ScreenLayerHeader.UpdatePlayerInfo x1
        // Async call: Sekai.ScreenLayerHome.ShowWebPaymentTermProductReflectDialog x1
        // Async call: Sekai.ScreenManager.CreateChainDialogPlayer x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SkipAlphaInStartAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x8 == 0) goto B14;
        // cmp w8, #5
        if (ArmCondition.NE) goto B13;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private UniTask SpawnMemberIllustEffectAsync(CancellationToken ct)
    {
        // Async MoveNext: 3056 bytes, 191 blocks, 67 conditional branches.
        // Async call: CP.GameObjectUtility.ChangeLayer x1
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleUtility.UnloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAndDownload x1
        // Async call: Sekai.ScreenLayerHome.IsEffectLoaded x1
        // Async call: Sekai.ScreenLayerHome.<>c__DisplayClass165_0..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.Component.get_transform x3
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x2
        // Async call: UnityEngine.LayerMask.NameToLayer x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Object.op_Inequality x4
        // Async call: UnityEngine.RectTransform.get_anchorMax x1
        // Async call: UnityEngine.RectTransform.get_anchorMin x1
        // Async call: UnityEngine.RectTransform.get_offsetMax x1
        // Async call: UnityEngine.RectTransform.get_offsetMin x1
        // Async call: UnityEngine.RectTransform.get_pivot x1
        // Async call: UnityEngine.RectTransform.set_anchorMax x1
        // Async call: UnityEngine.RectTransform.set_anchorMin x1
        // Async call: UnityEngine.RectTransform.set_offsetMax x1
        // Async call: UnityEngine.RectTransform.set_offsetMin x1
        // Async call: UnityEngine.RectTransform.set_pivot x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Async call: UnityEngine.Transform.GetSiblingIndex x1
        // Async call: UnityEngine.Transform.SetSiblingIndex x1
        // Async call: UnityEngine.Transform.get_parent x1
        // Generated implementations: 4, 3172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SpawnSlideEffectsAsync(CancellationToken ct)
    {
        // Async MoveNext: 2444 bytes, 157 blocks, 56 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleUtility.UnloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAndDownload x1
        // Async call: Sekai.HomeMemberIllustView.EnsureRectMask x1
        // Async call: Sekai.HomeMemberIllustView.SetTopPriorityChild x2
        // Async call: Sekai.ScreenLayerHome.InstantiateEffectFromBundle x2
        // Async call: Sekai.ScreenLayerHome.StopSlideEffects x1
        // Async call: Sekai.ScreenLayerHome.<>c__DisplayClass149_0..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.GameObject.get_transform x2
        // Async call: UnityEngine.Object.op_Equality x4
        // Async call: UnityEngine.Object.op_Inequality x4
        // Generated implementations: 4, 2476 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<float> StartModeSwitchEffectAsync(CancellationToken ct)
    {
        // Async MoveNext: 1000 bytes, 55 blocks, 21 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.ScreenLayerHome.SpawnMemberIllustEffectAsync x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 2, 1092 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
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

    private void StopSlideEffects(bool immediate = true)
    {
        if (x21 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B11;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B5:
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x0 == 0) goto B11;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private UniTaskVoid SwitchDisplayModeWithEffectAsync()
    {
        // Async MoveNext: 1452 bytes, 84 blocks, 35 conditional branches.
        // Async call: Sekai.ScreenLayerHome.RunModeSwitchFlowAsync x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 2, 1464 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void SwitchToAreaMode()
    {
        TailCall(Sekai.ScreenLayerHome.ApplyDisplayMode);
    }

    private UniTask SwitchToAreaModeAsync(CancellationToken ct)
    {
        // Async MoveNext: 1784 bytes, 120 blocks, 49 conditional branches.
        // Async call: Sekai.HomeMemberIllustView.FadeContentAlphaAsync x1
        // Async call: Sekai.HomeMemberIllustView.StopMemorialMovieAsync x1
        // Async call: Sekai.ScreenLayerHome.ApplyDisplayMode x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableRenderArea x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 1796 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SwitchToMemberIllustMode()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenLayerHome.ApplyDisplayMode);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        if (x0 == 0) goto B16;
        HomeMemberIllustView.Show(/* … */);
        if (x0 == 0) goto B16;
        HomeMemberIllustView.HasHeldMemorialMovieForCurrentSlot(/* … */);
        if (w0 == 0) goto B13;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.EnableRenderArea(/* … */);

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private UniTask SwitchToMemberIllustModeAsync(CancellationToken ct)
    {
        // Async MoveNext: 2056 bytes, 128 blocks, 50 conditional branches.
        // Async call: Sekai.HomeMemberIllustView.PreloadCurrentIllustAsync x1
        // Async call: Sekai.HomeMemberIllustView.PreloadMemorialMovieAsync x1
        // Async call: Sekai.ScreenLayerHome.ApplyDisplayMode x1
        // Async call: Sekai.ScreenLayerHome.LoadIllustAndSwitchModeAsync x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SwitchToMemberIllustModeWithEnterEffectAsync(CancellationToken ct)
    {
        // Async MoveNext: 1520 bytes, 100 blocks, 41 conditional branches.
        // Async call: Sekai.HomeMemberIllustEnterLoadingCover.Release x1
        // Async call: Sekai.HomeMemberIllustView.Hide x1
        // Async call: Sekai.ScreenLayerHome.ApplyDisplayMode x1
        // Async call: Sekai.ScreenLayerHome.LoadIllustAndEnterModeAsync x1
        // Async call: Sekai.ScreenLayerHome.ShouldRestoreViewOnEnterEffectInterrupted x1
        // Async call: Sekai.ScreenManager.EnableRenderArea x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void TransitionToBeginnerMissionV1Type(BeginnerMissionV1Type type)
    {
        // Generated implementations: 3, 284 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B67;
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

    B67:
        System.Enum.ToString(/* … */);
        // cmp w20, #5
        if (ArmCondition.GT) goto B73;
        // cmp w20, #2
        if (ArmCondition.GT) goto B81;
        if (w20 == 0) goto B4;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B4;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B4;
        goto B9;

    B73:
        // cmp w20, #8
        if (ArmCondition.GT) goto B84;
        // cmp w20, #6
        if (ArmCondition.EQ) goto B10;
        // cmp w20, #7
        if (ArmCondition.EQ) goto B38;
        // cmp w20, #8
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B66;
        goto B8;

    B81:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B4;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B4;
        // cmp w20, #5
        if (ArmCondition.NE) goto B9;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B66;

    B8:
        ScreenManager.PushUIScreen(/* … */);

    B9:
        return;

    B84:
        // cmp w20, #9
        if (ArmCondition.EQ) goto B14;
        // cmp w20, #0xa
        if (ArmCondition.EQ) goto B105;
        // cmp w20, #0xb
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B66;
        goto B8;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B66;
        goto B8;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B50;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 != 0) goto B93;
        UnresolvedCall();

    B93:
        if (x20 != 0) goto B97;
        if (w10 != 0) goto B116;
        UnresolvedCall();

    B116:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B97:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;
        goto B49;

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B50;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 != 0) goto B100;
        UnresolvedCall();

    B100:
        if (x1 != 0) goto B104;
        if (w10 != 0) goto B117;
        UnresolvedCall();

    B117:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B104:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;
        UnresolvedCall();
        goto B48;

    B105:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B50;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 != 0) goto B109;
        UnresolvedCall();

    B109:
        if (x1 != 0) goto B113;
        if (w10 != 0) goto B118;
        UnresolvedCall();

    B118:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B113:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;
        UnresolvedCall();

    B48:

    B49:
        ScreenLayerHome.ChangeAreaAndFocusShop(/* … */);
        return;

    B50:
        if (x8 == 0) goto B62;
        if ((w8 & (1UL << 0)) == 0) goto B63;

    B52:
        if (w8 == 0) goto B64;

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        if (w8 != 0) goto B115;
        UnresolvedCall();

    B115:
        CP.LogUtility.LogError(/* … */);
        return;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B52;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B53;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B66:
        UnresolvedCall();
    }

    private void TransitionToBeginnerMissionV2Type(BeginnerMissionV2Type type)
    {
        // Generated implementations: 3, 284 bytes total.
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
        // cmp w20, #0x10
        if (ArmCondition.HI) goto B48;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B71;
        goto B66;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B71;
        goto B66;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B71;
        goto B66;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B89;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x20 != 0) goto B78;
        if (w10 != 0) goto B111;
        UnresolvedCall();

    B111:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B78:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B89;
        UnresolvedCall();
        goto B88;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B89;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 != 0) goto B83;
        UnresolvedCall();

    B83:
        if (x20 != 0) goto B87;
        if (w10 != 0) goto B112;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B89;
        UnresolvedCall();

    B88:
        goto B47;

    B89:
        if (x8 == 0) goto B107;
        if ((w8 & (1UL << 0)) == 0) goto B108;

    B91:
        if (w8 == 0) goto B109;

    B92:
        if ((w8 & (1UL << 0)) != 0) goto B94;

    B93:
        UnresolvedCall();

    B94:
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        goto B106;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B98;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x21 != 0) goto B34;
        if (w9 != 0) goto B113;
        UnresolvedCall();

    B113:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B98;

    B47:
        ScreenLayerHome.ChangeAreaAndFocusShop(/* … */);

    B48:
        return;
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerProfile.BootArgs>(/* … */);
        if (x19 == 0) goto B71;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B71;
        goto B66;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B71;

    B66:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B98:
        if (x8 == 0) goto B67;
        if ((w8 & (1UL << 0)) == 0) goto B68;

    B100:
        if (w8 == 0) goto B69;

    B101:
        if ((w8 & (1UL << 0)) != 0) goto B103;

    B102:
        UnresolvedCall();

    B103:
        if (w8 != 0) goto B105;
        UnresolvedCall();

    B105:

    B106:
        CP.LogUtility.LogError(/* … */);
        return;

    B107:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B91;

    B108:
        UnresolvedCall();
        if (w8 != 0) goto B92;

    B109:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B93;
        goto B94;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B100;

    B68:
        UnresolvedCall();
        if (w8 != 0) goto B101;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B102;
        goto B103;

    B71:
        UnresolvedCall();
    }

    private UniTask<bool> TryReadCustomMusicScoreBanInfoAsync(UserCustomMusicScorePublishedBanInfo banInfo)
    {
        // Async MoveNext: 1380 bytes, 63 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>.get_Task x1
        // Async call: Sekai.Common1ButtonDialog.SetMessageBodyText x1
        // Async call: Sekai.ScreenLayerHome.<>c__DisplayClass193_0..ctor x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.Service.ReadCustomMusicScoreBanInfoService..ctor x1
        // Async call: Sekai.Service.ReadCustomMusicScoreBanInfoService.ExecuteAsync x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 3, 1580 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> TrySetupVirtualLiveIntroduction()
    {
        // Async MoveNext: 1684 bytes, 104 blocks, 50 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.TutorialManager.get_IsTutorial x1
        // Async call: Sekai.UIPartsBalloon.set_Enable x2
        // Async call: Sekai.UIPartsBalloon.set_MessageText x3
        // Async call: Sekai.VirtualLiveUtility.GetNearVirtualLiveState x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 1776 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool TryShowGachaAppealBalloon()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        AppealUtility.GetAppealMessageListByType(/* … */);
        if (x0 == 0) goto B11;
        MultiBalloonView.Setup(/* … */);

    B9:
        AppealUtility.GetAppealMessageListByType(/* … */);
        if (x0 == 0) goto B11;
        MultiBalloonView.Setup(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private bool TryShowMysekaiAppealBalloon(bool needsGachaAppeal, bool needsVirtualLiveAppeal)
    {
        // cmp w20, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B5;
        MultiBalloonView.DeleteAllBalloon(/* … */);
        return Result();

    B3:
        AppealUtility.GetAppealMessageListByType(/* … */);
        if (x0 == 0) goto B5;
        MultiBalloonView.Setup(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void UpdateArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x19 == 0) goto B6;
        TailCall(Sekai.AreaController.BootSetupUserAreaList);

    B6:
        UnresolvedCall();
    }

    public void UpdateCanEntryOfflineEventDialogByEventId(int offlineEventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B8;
        UnresolvedCall();

    B7:
        ApplicationLocalSettings.SaveToStorage(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateFriedInviteConetntView()
    {
        InvitationUtility.GetReceivedCount(/* … */);
        if (x19 == 0) goto B2;
        // cmp w0, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void UpdateHomeRefresh(APICore<UserHomeRefreshRequest, UserHomeRefreshResponse> refreshParam)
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
        if (x20 == 0) goto B41;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        UnresolvedCall();
        if (w9 == 0) goto B44;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;
        goto B27;

    B17:
        if (x8 == 0) goto B41;
        // cmp w8, #0x1d
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B21;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B21:

    B22:
        return;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (x21 == 0) goto B41;
        ScreenLayerInsertNoti.UpdateFriendRequestData(/* … */);
        ScreenLayerHome.CheckExistUpdateFriendNotices(/* … */);

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerHome.CheckExistNotices);

    B41:
        UnresolvedCall();
    }

    private void UpdateMemberIllustUiHideButton(bool visible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_ignoreParentGroups(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B12:
        TailCall(Sekai.ScreenLayerHome.ShowMemberIllustUiHideButtonTemporarily);

    B13:
        UnresolvedCall();
    }

    private UniTask WaitForMemberIllustEnterFocusReleasedAsync(CancellationToken ct)
    {
        // Async MoveNext: 1588 bytes, 90 blocks, 38 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 3, 1608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask WaitWhileMemberIllustEnterFocusOnHoldAsync(CancellationToken ct)
    {
        // Async MoveNext: 956 bytes, 58 blocks, 25 conditional branches.
        // Async call: Sekai.ScreenLayerHome.WaitForMemberIllustEnterFocusReleasedAsync x1
        // Generated implementations: 2, 968 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private HomeMemberIllustEnterPreparer get_EnterPreparer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        UnresolvedCall();
        CallConstructor<HomeMemberIllustEnterPreparer>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public ScreenLayerHome.HomeInitializeMode get_InitializeMode()
    {
        return Result();
    }

    public ScreenLayerHome.HomeInitializeProgress get_InitializeProgress()
    {
        return Result();
    }

    public bool get_IsFirstViewContentFinished()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B16;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B3:
        if (x19 == 0) goto B12;

    B4:
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B14;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B12:
        return Result();

    B13:

    B14:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();
    }

    internal bool get_IsMemberIllustEnterFocusOnHold()
    {
        return Result();
    }

    internal HomeMemberIllustView get_MemberIllustView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.GameObjectUtility.OrNull<object>);
    }

    private bool get_shouldShowMysekaiColorfulPassExpireDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UserDataManager.GetUserMysekaiColorfulPass(/* … */);
        if (x0 == 0) goto B7;
        // cmp x8, #1
        if (ArmCondition.LT) goto B7;
        if (w8 == 0) goto B8;
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.Purchase.PurchaseManager.ShouldCheckMysekaiColorfulPassExpired);

    B11:
        UnresolvedCall();
    }

    public void set_InitializeMode(ScreenLayerHome.HomeInitializeMode value)
    {
        return;
    }

    private void set_InitializeProgress(ScreenLayerHome.HomeInitializeProgress value)
    {
        return;
    }

}
