// Sekai.MultiLive.MultiLiveRoomMatchingController
namespace Sekai.MultiLive;

class MultiLiveRoomMatchingController
{
    public MultiLiveRoomMatchingController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>..ctor);
    }

    public void BootInitialize()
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

    B2:
        if (x0 == 0) goto B18;
        CP.Realtime.MultiplayCore<object>.DetachRoomModule(/* … */);
        if (x0 == 0) goto B18;
        CP.Realtime.MultiplayCore<object>.DetachGroupModuleAll(/* … */);
        if (x0 == 0) goto B18;
        CP.Realtime.MultiplayCore<object>.ClearListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        System.Int64.ToString(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = EnvironmentConfig.VersionData;
        if (x0 == 0) goto B18;
        if (x19 == 0) goto B18;
        TailCall(CP.Realtime.MultiplayCore<object>.Initialize);

    B18:
        UnresolvedCall();
    }

    protected override MultiplayControllerBase<MatchingRoom> GetStaticInstance()
    {
        TailCall(Sekai.MultiLive.MultiLiveRoomMatchingController.get_Instance);
    }

    public void LeaveRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(CP.Realtime.Room.Leave);

    B4:
        return;
    }

    private void OnConnected()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B7;

    B3:
        CheerfulCarnival.MultiplayControllerBase<object>.CancelCore(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 != 0) goto B3;

    B7:
        if (x0 == 0) goto B19;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B20;
        MultiLive.MatchingRoom.JoinOrCreatePublicPartyRoom(/* … */);
        return;

    B13:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B40;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B39;
        if (w8 != 0) goto B4;
        MultiLive.MatchingRoom.CreatePrivate(/* … */);
        return;

    B38:
        MultiLive.MatchingRoom.Create(/* … */);
        return;

    B39:
        CallIndirect(x9);
        return;

    B40:
        MultiLive.MatchingRoom.UnLockJoin(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool OnKickedFromRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        goto B6;

    B4:
        if (x8 == 0) goto B7;

    B6:
        CallIndirect(x9);
        return Result();

    B7:
        return Result();
    }

    public UniTask ReserveRoom(int masterMultiLiveLobbyId, LiveRuleType liveRuleType, Action<string, LiveRuleType> onComplete, Action<ErrorReason> onError, CancellationToken ctx)
    {
        // Async MoveNext: 1868 bytes, 81 blocks, 27 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.AttachRoomModule x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Async call: Sekai.MultiLive.MatchingRoom..ctor x1
        // Async call: Sekai.MultiLive.MatchingRoom.SetupReserveRoom x1
        // Async call: Sekai.MultiplayCore.Connect x1
        // Async call: Sekai.MultiplayCore.ReadyConnection x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void SetStaticInstance(MultiplayControllerBase<MatchingRoom> newInstance)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B14:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B6:
        if (x19 == 0) goto B17;
        // cmp w11, w9
        if (ArmCondition.HS) goto B18;
        // cmp w11, w9
        if (ArmCondition.LO) goto B12;

    B13:
        // cmp x9, x8
        TailCall(Unresolved);

    B17:
        TailCall(Unresolved);

    B18:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B13;

    B12:
        TailCall(Unresolved);
    }

    public void SetupFromLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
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

    B17:
        UnresolvedCall();
        CallConstructor<MultiLive.MatchingRoom>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        CP.Realtime.MultiplayCore<object>.TakeOverRoomModule(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public UniTask StartPrivateRoom(MultiLiveRoomMatchingController.PrivateRoomStartOptions options)
    {
        // Async MoveNext: 2352 bytes, 127 blocks, 42 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.AttachRoomModule x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.MultiplayControllerBase<object>.CancelCore x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Async call: Sekai.MultiLive.MatchingRoom..ctor x1
        // Async call: Sekai.MultiLive.MatchingRoom.SetupPrivatePartyMatching x1
        // Async call: Sekai.MultiplayCore.Connect x1
        // Async call: Sekai.MultiplayCore.ReadyConnection x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 5, 2544 bytes total.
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

    public UniTask StartPublicPartyMatching(MasterMultiLiveLobby lobby, Action onComplete, Action<ErrorReason> onError, CancellationToken ctx)
    {
        // Async MoveNext: 2056 bytes, 99 blocks, 33 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.AttachRoomModule x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.MultiplayControllerBase<object>.CancelCore x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Async call: Sekai.MultiLive.MatchingRoom..ctor x1
        // Async call: Sekai.MultiLive.MatchingRoom.SetupPublicPartyMatching x1
        // Async call: Sekai.MultiplayCore.Connect x1
        // Async call: Sekai.MultiplayCore.ReadyConnection x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 5, 2248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool get_Exist()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public override bool get_ExistInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static MultiLiveRoomMatchingController get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.DontDestroyOnLoad(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public MyPlayerStatusHandler get_MyPlayerStatusHandler()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public MultiLiveMatchingRoomAdapter get_RoomAdapter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

}
