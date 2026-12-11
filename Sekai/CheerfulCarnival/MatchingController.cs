// Sekai.CheerfulCarnival.MatchingController
namespace Sekai.CheerfulCarnival;

class MatchingController
{
    public MatchingController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        CP.Realtime.MultiplayCore<object>.DetachRoomModule(/* … */);
        if (x0 == 0) goto B19;
        CP.Realtime.MultiplayCore<object>.DetachGroupModuleAll(/* … */);
        if (x0 == 0) goto B19;
        CP.Realtime.MultiplayCore<object>.ClearListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        System.Int64.ToString(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = EnvironmentConfig.VersionData;
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B19;
        TailCall(CP.Realtime.MultiplayCore<object>.Initialize);

    B19:
        UnresolvedCall();
    }

    public override void ClearEventAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CheerfulCarnival.MultiplayControllerBase<object>.ClearEventAll(/* … */);
        TailCall(Unresolved);
    }

    public static void DestroyInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B0;
        UnresolvedCall();

    B0:
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B14;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B16;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(Unresolved);

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public static MatchingController GetOrCreateInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (w8 == 0) goto B10;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B28:
        UnresolvedCall();

    B6:
        return Result();

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B11:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B20;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if (w8 == 0) goto B34;
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B6;

    B34:
        UnresolvedCall();
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B6;

    B20:
        UnresolvedCall();
    }

    protected override MultiplayControllerBase<MatchingRoom> GetStaticInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    protected void OnConnectFailed()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnConnected()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B23;

    B3:
        CheerfulCarnival.MultiplayControllerBase<object>.CancelCore(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 != 0) goto B3;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B22;
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B51;
        if (x0 == 0) goto B22;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B54;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B18;
        if (w8 != 0) goto B4;
        CheerfulCarnival.MatchingRoom.JoinOrCreatePublicPartyRoom(/* … */);
        return;

    B51:
        if (x0 == 0) goto B22;
        CheerfulCarnival.MatchingRoom.RecreateRoom(/* … */);
        return;

    B18:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B55;
        if (w8 != 0) goto B4;
        CheerfulCarnival.MatchingRoom.UnLockJoin(/* … */);
        return;

    B54:
        CheerfulCarnival.MatchingRoom.Create(/* … */);
        return;

    B55:
        CallIndirect(x9);
        return;

    B22:
        UnresolvedCall();
    }

    private void OnOnlineStatus(bool isOnline)
    {
        if ((w1 & (1UL << 0)) != 0) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    public UniTask ReserveRoom(LiveRuleType liveRuleType, int eventId, int teamId, int masterMultiLiveLobbyId, Action<string, LiveRuleType> onComplete, Action<ErrorReason> onError, CancellationToken ctx)
    {
        // Async MoveNext: 1924 bytes, 88 blocks, 30 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.AttachRoomModule x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoom..ctor x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoom.SetupReserveRoom x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Async call: Sekai.MultiplayCore.Connect x1
        // Async call: Sekai.MultiplayCore.ReadyConnection x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2116 bytes total.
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

    protected override void SetStaticInstance(MultiplayControllerBase<MatchingRoom> instance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B31;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B26;

    B15:
        if (x20 == 0) goto B27;
        // cmp w11, w10
        if (ArmCondition.HS) goto B29;

    B27:
        if ((w9 & (1UL << 0)) == 0) goto B30;

    B28:
        TailCall(Unresolved);

    B29:
        // cmp x9, x8
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B30:
        UnresolvedCall();

    B31:
        TailCall(Unresolved);
    }

    public void SetupFromLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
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

    B23:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingRoom>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        CP.Realtime.MultiplayCore<object>.TakeOverRoomModule(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    public UniTask StartPrivateRoom(MatchingController.PrivateRoomStartOptions options)
    {
        // Async MoveNext: 2344 bytes, 125 blocks, 41 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.AttachRoomModule x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoom..ctor x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoom.SetupPrivatePartyMatching x1
        // Async call: Sekai.CheerfulCarnival.MultiplayControllerBase<object>.CancelCore x1
        // Async call: Sekai.CheerfulCarnivalPrivateRoomParamater..ctor x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Async call: Sekai.MultiplayCore.Connect x1
        // Async call: Sekai.MultiplayCore.ReadyConnection x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 5, 2536 bytes total.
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

    public UniTask StartPublicPartyMaching(int eventId, int teamId, int masterMultiLiveLobbyId, Action onComplete, Action<ErrorReason> onError, CancellationToken ctx)
    {
        // Async MoveNext: 2056 bytes, 97 blocks, 33 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.AttachRoomModule x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoom..ctor x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoom.SetupPartySettingCommon x1
        // Async call: Sekai.CheerfulCarnival.MultiplayControllerBase<object>.CancelCore x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.SetupMasterLobby x1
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
        return Result();
    }

    public UniTask StartRecreateRoom(MatchingRoom source, Action onComplete, Action onError)
    {
        // Async MoveNext: 1496 bytes, 74 blocks, 25 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.AttachRoomModule x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoom..ctor x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoom.SetupRecreateRoom x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Async call: Sekai.MultiplayCore.Connect x1
        // Async call: Sekai.MultiplayCore.ReadyConnection x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1508 bytes total.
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

    public override bool get_ExistInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static bool get_Exists()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static MatchingController get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public Action get_OnRequireRecreateRoom()
    {
        return Result();
    }

    private static void set_Instance(MatchingController value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public void set_OnRequireRecreateRoom(Action value)
    {
        TailCall(Unresolved);
    }

}
