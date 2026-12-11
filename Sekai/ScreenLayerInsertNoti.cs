// Sekai.ScreenLayerInsertNoti
namespace Sekai;

class ScreenLayerInsertNoti
{
    public ScreenLayerInsertNoti()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void AddFriendInviteData(List<UserInvitation> newRequests)
    {
        // Generated implementations: 1, 52 bytes total.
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
        if (x20 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        UnresolvedCall();
        CallConstructor<ScreenLayerInsertNoti.<>c__DisplayClass68_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        CallConstructor<ReceiveFriendInviteViewData>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        goto B4;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B20;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CancelAchivedMissionNotice()
    {
        TailCall(Sekai.ScreenLayerInsertNoti.CancelNotice);
    }

    public void CancelAll()
    {
        ScreenLayerInsertNoti.CancelNotice(/* … */);
        ScreenLayerInsertNoti.CancelNotice(/* … */);
        ScreenLayerInsertNoti.CancelNotice(/* … */);
        TailCall(Sekai.ScreenLayerInsertNoti.CancelNotice);
    }

    public void CancelFriendInvite()
    {
        TailCall(Sekai.ScreenLayerInsertNoti.CancelNotice);
    }

    public void CancelFriendNotice()
    {
        TailCall(Sekai.ScreenLayerInsertNoti.CancelNotice);
    }

    public void CancelLiveBonusNotice()
    {
        TailCall(Sekai.ScreenLayerInsertNoti.CancelNotice);
    }

    private void CancelNotice(ScreenLayerInsertNoti.StateType cancelType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B15;
        if (x21 == 0) goto B13;
        goto B8;

    B7:
        if (x0 == 0) goto B15;

    B8:
        // cmp w8, #0
        if (ArmCondition.LE) goto B14;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        // cmp w8, w20
        if (ArmCondition.EQ) goto B7;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        goto B7;

    B11:
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        // cmp w8, w20
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B15;

    B13:
        // cmp w8, #1
        if (ArmCondition.GE) goto B11;

    B14:
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();
    }

    private void ChangeStateTo(ScreenLayerInsertNoti.StateType to)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (w19 == 0) goto B10;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B10:
        CP.SystemUtility.SafeCallback(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void Execute()
    {
        ScreenLayerInsertNoti.ExecuteFriendRequestNoritce(/* … */);
        TailCall(Sekai.ScreenLayerInsertNoti.ExecuteArchivedMissionNotice);
    }

    public void ExecuteArchivedMissionNotice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B10;

    B8:
        TailCall(Sekai.ScreenLayerInsertNoti.RegisterNextNoticeTypeOf);

    B9:
        return;

    B10:
        TailCall(Sekai.ScreenLayerInsertNoti.ChangeStateTo);

    B11:
        UnresolvedCall();
    }

    public void ExecuteFriendInviteNoitce()
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B17;

    B16:
        TailCall(Sekai.ScreenLayerInsertNoti.RegisterNextNoticeTypeOf);

    B17:
        TailCall(Sekai.ScreenLayerInsertNoti.ChangeStateTo);

    B18:
        UnresolvedCall();
    }

    public void ExecuteFriendRequestNoritce()
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B17;

    B16:
        TailCall(Sekai.ScreenLayerInsertNoti.RegisterNextNoticeTypeOf);

    B17:
        TailCall(Sekai.ScreenLayerInsertNoti.ChangeStateTo);

    B18:
        UnresolvedCall();
    }

    public void ExecuteLiveBonusNotice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        // cmp w11, w10
        if (ArmCondition.LO) goto B20;
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        LiveBonusNoticeState.AddNoticeData(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        TailCall(System.Array.Clear);

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B19;

    B16:
        TailCall(Sekai.ScreenLayerInsertNoti.RegisterNextNoticeTypeOf);

    B17:

    B18:
        return;

    B19:
        TailCall(Sekai.ScreenLayerInsertNoti.ChangeStateTo);

    B20:
        UnresolvedCall();
    }

    public void FakeFinishFriendInvite(string invitationId, bool isApprove)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.FriendInvitingNoticeState.FakeFinishRequest);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void GotoNextState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        ScreenLayerInsertNoti.ChangeStateTo(/* … */);
        return;

    B5:
        TailCall(Sekai.ScreenLayerInsertNoti.ChangeStateTo);

    B6:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B4:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B18;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 != 0) goto B11;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<InsertNoticeWaitState>(/* … */);
        if (x21 == 0) goto B18;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AchivedMissionNoticeState>(/* … */);
        if (x21 == 0) goto B18;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<FriendRequestingNoticeState>(/* … */);
        if (x21 == 0) goto B18;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<LiveBonusNoticeState>(/* … */);
        if (x21 == 0) goto B18;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<FriendInvitingNoticeState>(/* … */);
        if (x21 == 0) goto B18;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B18;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void OnChangeUILayer(MenuScreenType screenType)
    {
        // cmp w1, #0x25
        if (ArmCondition.LE) goto B5;
        // cmp w1, #0x7b
        if (ArmCondition.EQ) goto B7;
        // cmp w1, #0x102
        if (ArmCondition.EQ) goto B7;
        // cmp w1, #0x94
        if (ArmCondition.EQ) goto B7;
        goto B8;

    B5:
        if (ArmCondition.HI) goto B8;
        // tst x8, x9
        if (ArmCondition.EQ) goto B8;

    B7:
        TailCall(Sekai.InvitationUtility.CancelNoticeView);

    B8:
        return;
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
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.SetSiblingIndex);

    B2:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void PauseCalcWaitTime()
    {
        return;
    }

    private void RegisterNextNoticeTypeOf(ScreenLayerInsertNoti.StateType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.EQ) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public UniTask RegisterWaitTimeSecAsync(CancellationToken cancelToken, ScreenLayerInsertNoti.StateType type, float maxWaitTime, bool ignorePause)
    {
        // Async MoveNext: 824 bytes, 51 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 836 bytes total.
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

    public void ResumeCalcWaitTime()
    {
        return;
    }

    public void UpdateBeginnerMissionData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B10;

    B9:
        // cmp w24, w8
        if (ArmCondition.GE) goto B20;

    B10:
        if (x8 == 0) goto B25;
        if (x23 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterBeginnerMission(/* … */);
        UnresolvedCall();
        CallConstructor<MissionNoticeViewData>(/* … */);
        if (x21 == 0) goto B22;
        if (x22 == 0) goto B24;
        UnresolvedCall();
        if (x20 == 0) goto B21;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B14;
        goto B9;

    B20:
        return;

    B21:
        UnresolvedCall();
        goto B54;

    B22:
        UnresolvedCall();
        goto B54;

    B23:
        UnresolvedCall();
        goto B54;

    B24:
        UnresolvedCall();
        goto B54;

    B25:
        UnresolvedCall();
        goto B54;

    B26:
        UnresolvedCall();
        goto B54;

    B27:
        UnresolvedCall();
        goto B54;

    B28:
        UnresolvedCall();
        goto B54;

    B29:
        UnresolvedCall();
        goto B54;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        TailCall(CP.LogUtility.LogException);

    B53:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateBeginnerMissionV2Data()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B26;
        if (x23 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B11;

    B10:
        // cmp w24, w8
        if (ArmCondition.GE) goto B18;

    B11:
        if (x20 == 0) goto B19;
        if ((w9 & (1UL << 0)) == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterBeginnerMissionV2(/* … */);
        UnresolvedCall();
        CallConstructor<MissionNoticeViewData>(/* … */);
        if (x21 == 0) goto B22;
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x20 == 0) goto B23;
        UnresolvedCall();
        goto B10;

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B46;

    B20:
        UnresolvedCall();
        goto B46;

    B21:
        UnresolvedCall();
        goto B46;

    B22:
        UnresolvedCall();
        goto B46;

    B23:
        UnresolvedCall();
        goto B46;

    B24:
        UnresolvedCall();
        goto B46;

    B25:
        UnresolvedCall();
        goto B46;

    B26:
        UnresolvedCall();
        goto B46;

    B27:
        UnresolvedCall();
        goto B46;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        TailCall(CP.LogUtility.LogException);

    B45:
        UnresolvedCall();
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateCharacterMissionData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        UserDataManager.GetCharacterMissionAll(/* … */);
        if (x0 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B76;
        goto B7;

    B6:
        // cmp w9, w8
        if (ArmCondition.GE) goto B76;

    B7:
        if (x22 == 0) goto B37;
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B92;

    B91:
        // cmp w21, w8
        if (ArmCondition.GE) goto B6;

    B92:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B28;
        if (x0 == 0) goto B29;
        MasterDataManager.GetCharacterMissionV2(/* … */);
        CharacterArchiveMissionUtility.GetNearestParameterGroupIfExMission(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<NotifiedAchievedMissionCache>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B100;
        UserDataManager.IsNoticedMission(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B91;
        _ = UserCharacterMissionV2.CharacterMissionType;
        // cmp w0, #0xa
        if (ArmCondition.EQ) goto B95;
        _ = UserCharacterMissionV2.CharacterMissionType;
        // cmp w0, #0xc
        if (ArmCondition.EQ) goto B95;
        _ = UserCharacterMissionV2.CharacterMissionType;
        // cmp w0, #0xb
        if (ArmCondition.EQ) goto B95;
        _ = UserCharacterMissionV2.CharacterMissionType;
        // cmp w0, #0x17
        if (ArmCondition.NE) goto B23;

    B95:
        _ = UserCharacterMissionV2.CharacterMissionType;
        if (x8 == 0) goto B31;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B99;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        UserDataManager.AddNotifiedMissionCache(/* … */);
        goto B91;

    B99:
        _ = UserCharacterMissionV2.CharacterMissionType;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B23:
        UnresolvedCall();
        CallConstructor<MissionNoticeViewData>(/* … */);
        if (x27 == 0) goto B34;
        _ = UserCharacterMissionV2.CharacterMissionType;
        CharacterArchiveMissionUtility.IsExMissionByMissionType(/* … */);
        if (x24 == 0) goto B35;
        CharacterArchiveMissionUtility.ReplaceMissionSentence(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B33;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        UserDataManager.AddNotifiedMissionCache(/* … */);
        goto B91;

    B100:
        UnresolvedCall();
        goto B85;

    B28:
        UnresolvedCall();
        goto B85;

    B29:
        UnresolvedCall();
        goto B85;

    B30:
        UnresolvedCall();
        goto B85;

    B31:
        UnresolvedCall();
        goto B85;

    B32:
        UnresolvedCall();
        goto B85;

    B33:
        UnresolvedCall();
        goto B85;

    B34:
        UnresolvedCall();
        goto B85;

    B35:
        UnresolvedCall();
        goto B85;

    B36:
        UnresolvedCall();
        goto B85;

    B37:
        UnresolvedCall();
        goto B85;

    B38:
        UnresolvedCall();
        goto B85;

    B39:
        UnresolvedCall();
        goto B85;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        CP.LogUtility.LogException(/* … */);

    B76:
        return;

    B84:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateEventMissionData()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        UserDataManager.GetEventMissionList(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x20 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterEventMission(/* … */);
        UnresolvedCall();
        CallConstructor<MissionNoticeViewData>(/* … */);
        if (x21 == 0) goto B25;
        if (x22 == 0) goto B23;
        UnresolvedCall();
        if (x20 == 0) goto B26;
        UnresolvedCall();
        goto B6;

    B19:

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B29;

    B21:
        return;

    B22:
        UnresolvedCall();
        goto B65;

    B23:
        UnresolvedCall();
        goto B65;

    B24:
        UnresolvedCall();
        goto B65;

    B25:
        UnresolvedCall();
        goto B65;

    B26:
        UnresolvedCall();
        goto B65;

    B27:
        UnresolvedCall();
        goto B65;

    B28:
        UnresolvedCall();
        goto B65;

    B29:
        UnresolvedCall();
        goto B65;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        goto B64;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w19, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        goto B20;

    B63:
        UnresolvedCall();

    B64:
        // cmp w19, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        CP.LogUtility.LogException(/* … */);
        goto B21;

    B55:
        UnresolvedCall();
        UnresolvedCall();

    B65:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateFriendRequestData(UserFriend[] newRequests)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B5;

    B6:
        return;
    }

    public void UpdateHonorMissionData()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B31;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x25 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<MissionNoticeViewData>(/* … */);
        if (x21 == 0) goto B27;
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x20 == 0) goto B28;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B16;
        goto B6;

    B22:

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B33;

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B59;

    B26:
        UnresolvedCall();
        goto B59;

    B27:
        UnresolvedCall();
        goto B59;

    B28:
        UnresolvedCall();
        goto B59;

    B29:
        UnresolvedCall();
        goto B59;

    B30:
        UnresolvedCall();
        goto B59;

    B31:
        UnresolvedCall();
        goto B59;

    B32:
        UnresolvedCall();
        goto B59;

    B33:
        UnresolvedCall();
        goto B59;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        goto B53;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w20, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        goto B23;

    B52:
        UnresolvedCall();

    B53:
        // cmp w20, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        CP.LogUtility.LogException(/* … */);
        goto B24;

    B58:
        UnresolvedCall();
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateLiveBonusData(List<ValueTuple<string, int>> data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void UpdateNormalMissionData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B10;

    B9:
        // cmp w24, w8
        if (ArmCondition.GE) goto B20;

    B10:
        if (x8 == 0) goto B25;
        if (x23 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterNormalMission(/* … */);
        UnresolvedCall();
        CallConstructor<MissionNoticeViewData>(/* … */);
        if (x21 == 0) goto B22;
        if (x22 == 0) goto B24;
        UnresolvedCall();
        if (x20 == 0) goto B21;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B14;
        goto B9;

    B20:
        return;

    B21:
        UnresolvedCall();
        goto B54;

    B22:
        UnresolvedCall();
        goto B54;

    B23:
        UnresolvedCall();
        goto B54;

    B24:
        UnresolvedCall();
        goto B54;

    B25:
        UnresolvedCall();
        goto B54;

    B26:
        UnresolvedCall();
        goto B54;

    B27:
        UnresolvedCall();
        goto B54;

    B28:
        UnresolvedCall();
        goto B54;

    B29:
        UnresolvedCall();
        goto B54;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        TailCall(CP.LogUtility.LogException);

    B53:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<MissionNoticeViewData> get_AchievedMissionNotices()
    {
        return Result();
    }

    public ScreenLayerInsertNoti.StateType get_CurrentNoticeType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        return Result();
    }

    public List<ReceiveFriendInviteViewData> get_FriendInviteNotices()
    {
        return Result();
    }

    public List<UserFriend> get_FriendRequestNotices()
    {
        return Result();
    }

    public List<ValueTuple<string, int>> get_LiveBonusNotices()
    {
        return Result();
    }

    public List<InsertNoticeRoot> get_Notices()
    {
        return Result();
    }

    public Action get_OnUpdateFriendInviteNotice()
    {
        return Result();
    }

    public Action get_OnUpdateFriendRequestNotice()
    {
        return Result();
    }

    public InsertNoticeRoot get_OtherNoticeCountRoot()
    {
        return Result();
    }

    public bool get_PauseViewWaitTime()
    {
        return Result();
    }

    public bool get_ShowAnyNotice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        return Result();

    B4:
        return Result();
    }

    private void set_FriendInviteNotices(List<ReceiveFriendInviteViewData> value)
    {
        TailCall(Unresolved);
    }

    private void set_FriendRequestNotices(List<UserFriend> value)
    {
        TailCall(Unresolved);
    }

    private void set_LiveBonusNotices(List<ValueTuple<string, int>> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateFriendInviteNotice(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateFriendRequestNotice(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_PauseViewWaitTime(bool value)
    {
        return;
    }

}
