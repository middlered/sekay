// Sekai.RankLive.Realtime.MatchingMatchMaker
namespace Sekai.RankLive.Realtime;

class MatchingMatchMaker
{
    public MatchingMatchMaker(IConnection<MatchingRoomStatusDefine.MessageId> roomHandler)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CallConstructor<CP.Realtime.Room>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        System.Int64.ToString(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private bool CheckMatchingJoinRequest(MatchingJoinRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 != 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        // cmp x19, #0
        return Result();

    B11:
        UnresolvedCall();
    }

    public void ClearAllCallbacks()
    {
        TailCall(Unresolved);
    }

    private void Disconnect(bool isForceShutDown)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B30;

    B28:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B17;

    B29:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B28;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (w20 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        TailCall(CP.Realtime.MultiplayCore<object>.ForceShutdown);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B21;
        CallIndirect(x9);

    B21:
        return;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        TailJumpIndirect(x2);

    B26:
        UnresolvedCall();
    }

    private void HandleHealthCheckRequest()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B35;

    B33:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;
        goto B8;

    B34:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B33;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if (w0 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (x0 != 0) goto B36;

    B16:
        goto B27;

    B17:
        if (x0 == 0) goto B16;

    B36:
        _ = RankLive.Room.RankMatchMatchingRoom.OpponentPlayer;
        // cmp x0, #0
        if (x0 == 0) goto B26;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B27;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) == 0) goto B28;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.MatchingHealthCheckResponse>(/* … */);
        if (x8 == 0) goto B25;
        CallIndirect(x9);

    B25:
        return;

    B26:

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B28:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B23;
        goto B22;

    B30:
        UnresolvedCall();
    }

    private void InitializeMultiPlayCore(string userId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;

    B6:
        CP.Realtime.MultiplayCore<object>.DetachRoomModule(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        CP.Realtime.MultiplayCore<object>.DetachGroupModuleAll(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        CP.Realtime.MultiplayCore<object>.ClearListener(/* … */);
        RankLive.Realtime.MatchingMatchMaker.RegisterCoreCallbacks(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B17;

    B14:
        _ = EnvironmentConfig.VersionData;
        if (x0 != 0) goto B18;
        goto B20;

    B16:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        _ = EnvironmentConfig.VersionData;
        if (x0 == 0) goto B20;

    B18:
        if (x20 == 0) goto B20;
        TailCall(CP.Realtime.MultiplayCore<object>.Initialize);

    B20:
        UnresolvedCall();
    }

    private void LeaveFromRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B26;

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B17;

    B25:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B24;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;
        TailCall(CP.Realtime.Room.Leave);

    B17:
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x8);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private bool MatchingRequestCancelCheck(MatchingJoinRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void OnAuthCallback(bool success, MatchingJoinRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        return;
    }

    private void OnConnectFailed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;
    }

    private void OnConnected()
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        RankLive.Realtime.MatchingMatchMaker.MatchingRequestCancelCheck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B12;
        RankLive.Room.RankMatchMatchingRoom.JoinOrCreate(/* … */);

    B6:
        return;

    B7:
        if (x8 == 0) goto B12;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B6;
        CallIndirect(x9);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnDisconnected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;
    }

    private void OnErrorDisconnected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;
    }

    private void OnException(bool isForceShutDown)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;
    }

    private void OnOffline()
    {
        return;
    }

    private void OnOnlineStatus(bool isOnline)
    {
        return;
    }

    private UniTask<bool> ReadyConnectionAsync()
    {
        // Async MoveNext: 896 bytes, 40 blocks, 14 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MultiplayCore.ReadyConnection x1
        // Async call: Sekai.RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>..ctor x1
        // Generated implementations: 2, 988 bytes total.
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

    public void RegisterCoreCallbacks()
    {
        // Generated implementations: 2, 456 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B48;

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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B8;
        // cmp x9, x1
        if (ArmCondition.NE) goto B49;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B13;
        // cmp x9, x1
        if (ArmCondition.NE) goto B49;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B18;
        // cmp x9, x1
        if (ArmCondition.NE) goto B49;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B23;
        // cmp x9, x1
        if (ArmCondition.NE) goto B49;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B28;
        // cmp x9, x1
        if (ArmCondition.NE) goto B49;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B44;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B38;
        // cmp x9, x1
        if (ArmCondition.NE) goto B49;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B46;
        UnresolvedCall();
        if (x0 != 0) goto B47;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B46:

    B47:
        TailCall(Unresolved);

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public void Send(Request<MatchMakeDefine.MessageId> request, bool isReliable = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B25;
        // cmp w8, #2
        if (ArmCondition.GT) goto B31;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        TailCall(Sekai.RankLive.Realtime.MatchingMatchMaker.LeaveFromRoom);

    B31:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #5
        if (ArmCondition.NE) goto B12;
        TailCall(Sekai.RankLive.Realtime.MatchingMatchMaker.HandleHealthCheckRequest);

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (w8 == 0) goto B23;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);
        return;

    B5:
        // cmp x9, x8
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B9:
        // cmp x9, x8
        if (ArmCondition.NE) goto B36;

    B36:
        TailCall(Sekai.RankLive.Realtime.MatchingMatchMaker.Disconnect);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B25:
        UnresolvedCall();
    }

    private UniTask SendMatchingJoinRequest(MatchingJoinRequest request)
    {
        // Async MoveNext: 1600 bytes, 89 blocks, 31 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.AttachRoomModule x1
        // Async call: CP.Realtime.Room..ctor x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Async call: Sekai.MultiplayCore.Connect x1
        // Async call: Sekai.RankLive.Realtime.MatchingMatchMaker.CheckMatchingJoinRequest x1
        // Async call: Sekai.RankLive.Realtime.MatchingMatchMaker.InitializeMultiPlayCore x1
        // Async call: Sekai.RankLive.Realtime.MatchingMatchMaker.MatchingRequestCancelCheck x1
        // Async call: Sekai.RankLive.Realtime.MatchingMatchMaker.ReadyConnectionAsync x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1844 bytes total.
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

    private MultiplayCore get_Core()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SingletonMonoBehaviour<object>.get_Instance);
    }

    public Action<ResponseStatus, Response<MatchMakeDefine.MessageId>> get_Response()
    {
        return Result();
    }

    public RankMatchMatchingRoom get_Room()
    {
        return Result();
    }

    public void set_Response(Action<ResponseStatus, Response<MatchMakeDefine.MessageId>> value)
    {
        TailCall(Unresolved);
    }

    private void set_Room(RankMatchMatchingRoom value)
    {
        TailCall(Unresolved);
    }

}
