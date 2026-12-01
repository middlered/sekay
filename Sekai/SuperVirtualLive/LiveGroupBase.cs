// Sekai.SuperVirtualLive.LiveGroupBase
namespace Sekai.SuperVirtualLive;

class LiveGroupBase
{
    protected LiveGroupBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B4;
        TailCall(CP.Realtime.Group..ctor);

    B4:
        UnresolvedCall();
        TailCall(CP.Realtime.Group..ctor);
    }

    public UniTask Connect(CancellationToken token)
    {
        // Async MoveNext: 2540 bytes, 177 blocks, 69 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.Realtime.Room.GetPlayer x1
        // Async call: CP.Realtime.Room.get_MyPlayer x2
        // Async call: CP.Realtime.SyncProperty.AddSendData x1
        // Async call: CP.Realtime.SyncProperty.ClearSendData x1
        // Async call: CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType> x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.SuperVirtualLive.LiveGroupBase.CreateChatChannelName x1
        // Async call: Sekai.SuperVirtualLive.LiveGroupBase.GetChatCandidatePlayer x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.String.op_Equality x1
        // Async call: System.String.op_Inequality x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 3, 2592 bytes total.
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

    protected void CreateChatChannelName(Action<string> callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B53:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B22;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        CallIndirect(x9);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B24;
        if (x9 != 0) goto B63;
        if (x9 == 0) goto B26;

    B63:
        UnresolvedCall();
        CallConstructor<GetUserVirtualLiveChannelAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B25;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B57:
        return;

    B11:
        if (x8 == 0) goto B57;
        CallIndirect(x9);
        goto B57;

    B13:
        if (x8 == 0) goto B57;
        CallIndirect(x9);
        goto B57;

    B64:
        UnresolvedCall();
        goto B49;

    B21:
        UnresolvedCall();
        goto B49;

    B22:
        UnresolvedCall();
        goto B49;

    B23:
        UnresolvedCall();
        goto B49;

    B24:
        UnresolvedCall();
        goto B49;

    B25:
        UnresolvedCall();
        goto B49;

    B26:
        UnresolvedCall();
        goto B49;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CP.LogUtility.LogException(/* … */);
        if (x8 == 0) goto B57;
        CallIndirect(x9);
        return;

    B48:
        UnresolvedCall();
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual void CreateMatchingCondition()
    {
        return;
    }

    protected virtual void CreateReentryMatchingCondition(int scheduleId)
    {
        return;
    }

    protected void DirectJoin(string groupId)
    {
        CallIndirect(x9);
        TailCall(CP.Realtime.Group.DirectJoin);
    }

    public void FindGroupId()
    {
        CallIndirect(x9);
        TailCall(CP.Realtime.Group.FindGroupId);
    }

    protected virtual int GetChannelApiPlayerCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count);

    B5:
        UnresolvedCall();
    }

    protected Player GetChatCandidatePlayer()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B25;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x1 != 0) goto B44;
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B29;
        if (x0 == 0) goto B30;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #3
        if (ArmCondition.NE) goto B15;
        goto B27;

    B25:
        goto B28;

    B26:

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        return Result();

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void GetMatchingCondition(out int scheduleId, out int channelNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x0 == 0) goto B6;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        TailCall(CP.Realtime.Group.Initialize);
    }

    public void Join()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.SuperVirtualLive.LiveGroupBase.CreateChatChannelName);
    }

    protected virtual void JoinCore(string groupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B10;
        CallIndirect(x9);
        SuperVirtualLive.LiveGroupBase.GetMatchingCondition(/* … */);
        CP.Realtime.Group.MatchingJoinOrCreate(/* … */);
        return;

    B10:
        CallIndirect(x9);
        CP.Realtime.Group.DirectJoin(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void Leave()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        CP.Realtime.Group.LeaveById(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void MatchingJoin()
    {
        CallIndirect(x9);
        SuperVirtualLive.LiveGroupBase.GetMatchingCondition(/* … */);
        CP.Realtime.Group.MatchingJoinOrCreate(/* … */);
        return;
    }

    protected override void OnFindGroupId(string[] groupIds)
    {
        CP.Realtime.Group.OnFindGroupId(/* … */);
        if (x19 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    protected void OnFinishVirtualLiveChannelAPI(APICore<UserVirtualLiveChannelRequest, UserVirtualLiveChannelResponse> core)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x8 == 0) goto B13;
        TailJumpIndirect(x3);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected void OnGenerateChatChannel(string groupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnJoinGroup(string groupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        CallIndirect(x9);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected override void OnJoinGroupFailed(Group.JoinFailedCause cause)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;
    }

    protected override void OnLeaveGroup(string groupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    protected override void OnLeaveGroupFailed(Group.JoinFailedCause cause)
    {
        return;
    }

    protected override void OnVerifyGroupJoin(JoinVerifyPayload data)
    {
        CP.Realtime.Group.OnVerifyGroupJoin(/* … */);
        if (w8 == 0) goto B10;
        return;

    B10:
        if ((w21 & (1UL << 0)) == 0) goto B3;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.LiveGroupBase.GetMatchingCondition(/* … */);
        CP.Realtime.Group.RegisterChannel(/* … */);
        CP.Realtime.Group.InvokeJoinGroup(/* … */);
        return;

    B3:
        if (x0 == 0) goto B8;
        SuperVirtualLive.LiveRoomBase.ClearChatChannel(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.SuperVirtualLive.LiveGroupBase.CreateChatChannelName);

    B8:
        UnresolvedCall();
    }

    protected override void OnVerifyGroupJoinFailed()
    {
        if (w8 == 0) goto B2;
        return;

    B2:
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        SuperVirtualLive.LiveRoomBase.ClearChatChannel(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.SuperVirtualLive.LiveGroupBase.CreateChatChannelName);

    B6:
        UnresolvedCall();
    }

    public virtual void Setup(LiveRoomBase roomBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public virtual void Update()
    {
        return;
    }

    public void UpdateMatching(int scheduleId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B9;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();

    B8:
        return;

    B9:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B17;
        SuperVirtualLive.LiveRoomBase.ClearChatChannel(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        SuperVirtualLive.LiveGroupBase.CreateChatChannelName(/* … */);
        return;

    B16:
        CP.Realtime.Group.VerifyGroupJoin(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public bool get_IsValidLiveGroup()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public string get_LiveGroupId()
    {
        return Result();
    }

    public Action<OtherRoomActionData> get_OnReceiveOtherRoomAction()
    {
        return Result();
    }

    public Action<OtherRoomMessageData> get_OnReceiveOtherRoomMessage()
    {
        return Result();
    }

    public LiveGroupBase.VerifyMode get_VerifyJoinMode()
    {
        return Result();
    }

    protected void set_LiveGroupId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveOtherRoomAction(Action<OtherRoomActionData> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveOtherRoomMessage(Action<OtherRoomMessageData> value)
    {
        TailCall(Unresolved);
    }

    public void set_VerifyJoinMode(LiveGroupBase.VerifyMode value)
    {
        return;
    }

}
