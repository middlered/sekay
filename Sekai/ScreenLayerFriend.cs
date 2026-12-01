// Sekai.ScreenLayerFriend
namespace Sekai;

class ScreenLayerFriend
{
    public ScreenLayerFriend()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
    {
        // Generated implementations: 2, 300 bytes total.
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
        ScreenLayer.Awake(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<FriendListState>(/* … */);
        if (x20 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ApprovalPendingFriendListState>(/* … */);
        if (x20 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<FriendProfileState>(/* … */);
        if (x20 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ReceiveFriendInviteListState>(/* … */);
        if (x20 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void ChangeState(ScreenLayerFriend.TabCellData selectTab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerFriend.RefreshTabBadge(/* … */);
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void ClosedProfile()
    {
        return;
    }

    private void InitializeFriendInviteCampaignButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterFriendInvitationCampaignInSession(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        if (x20 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Generated implementations: 2, 192 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B27;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;

    B6:
        if (x8 == 0) goto B9;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B20;

    B9:
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.ShowBackground(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = UnityEngine.Application.internetReachability;
        if (w0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B18;
        if (w8 != 0) goto B19;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.FriendUtility.RefreshFriend);

    B18:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.InvitationUtility.RequestList);

    B19:
        return;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B27;
        // cmp x8, x9
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        goto B10;

    B27:
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    private void OnClickFriendInviteCampaignButton()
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

    protected override void OnExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Clear);

    B5:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnFinishFriendAPI(APICore<EmptyRequest, SuiteUser> core)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        ScreenLayer.ScreenBootDone(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B6:
        return;

    B7:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.InvitationUtility.RequestList);

    B8:

    B9:
        UnresolvedCall();
    }

    private void OnFinishFriendListAPI(APICore<EmptyRequest, SuiteUser> core)
    {
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnFinishInviteAPI(APICore<EmptyRequest, GetUserInvitationResponse> core)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.FriendUtility.RefreshFriend);

    B7:
        return;

    B8:

    B9:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        // Async MoveNext: 1136 bytes, 66 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.TutorialUtility.ShowTutorialSlideByType x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerFriend.SetupTabs(/* … */);
        ScreenLayerFriend.InitializeFriendInviteCampaignButton(/* … */);
        if (w8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    protected override void OnScreenStart()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B9:
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B22;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B17:
        if (x19 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        ScreenLayerHeader.AlphaScreenName(/* … */);

    B32:
        TailCall(Sekai.ScreenLayerHeader.HideBackUIScreen);

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B20:
        if (x20 == 0) goto B24;
        ScreenLayerInsertNoti.CancelFriendNotice(/* … */);

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B9;
        ScreenLayerFriend.ChangeState(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void OpenProfileOf(long userId, FriendRequestSentLocation location)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void RefreshTabBadge()
    {
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B3:
        if (x23 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        FriendUtility.CheckExistUpdateFriendRequestList(/* … */);
        goto B7;

    B6:

    B7:
        if (x8 == 0) goto B11;
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.UIPartsLeftTabListBase.Refresh);

    B11:
        UnresolvedCall();
    }

    private void SetupTabs()
    {
        // Generated implementations: 2, 60 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B28;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        // cmp w8, #2
        if (ArmCondition.LS) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B26;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x1 != 0) goto B32;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B29;
        CallIndirect(x9);

    B26:
        ScreenLayerFriend.RefreshTabBadge(/* … */);
        return;

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B4:
        return;
    }

    public HashSet<ScreenLayerFriend.StateType> get_CallStateHashSet()
    {
        return Result();
    }

    public bool get_IgnoreExitProcess()
    {
        return Result();
    }

    public Action get_OnUpdateFriendList()
    {
        return Result();
    }

    public long get_OpenProfileUserId()
    {
        return Result();
    }

    public FriendRequestSentLocation get_RequestLocation()
    {
        return Result();
    }

    private void set_CallStateHashSet(HashSet<ScreenLayerFriend.StateType> value)
    {
        TailCall(Unresolved);
    }

    public void set_IgnoreExitProcess(bool value)
    {
        return;
    }

    public void set_OnUpdateFriendList(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_OpenProfileUserId(long value)
    {
        return;
    }

    private void set_RequestLocation(FriendRequestSentLocation value)
    {
        return;
    }

}
