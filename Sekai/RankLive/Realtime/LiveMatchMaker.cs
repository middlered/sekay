// Sekai.RankLive.Realtime.LiveMatchMaker
namespace Sekai.RankLive.Realtime;

class LiveMatchMaker
{
    public LiveMatchMaker()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        RankLive.Realtime.LiveMatchMaker.InitializeCore(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        System.Int64.ToString(/* … */);
        TailCall(Unresolved);

    B6:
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B12;
        if (w19 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        TailCall(CP.Realtime.MultiplayCore<object>.ForceShutdown);

    B12:
        return;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        TailJumpIndirect(x2);

    B17:
        UnresolvedCall();
    }

    private void HandleHealthCheckRequest()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B47;

    B4:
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
        if (x0 == 0) goto B47;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B50;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B10:
        if (x20 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.HS) goto B31;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if (w0 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (x20 != 0) goto B52;
        goto B28;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B23:
        if (x20 == 0) goto B26;
        // cmp w11, w10
        if (ArmCondition.LO) goto B26;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B33;

    B26:
        goto B29;

    B27:
        if (x20 != 0) goto B52;

    B28:

    B29:

    B30:
        goto B39;

    B31:
        // cmp x9, x8
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B33:

    B52:
        _ = RankLive.Realtime.RankMatchLiveRoom.OpponentPlayer;
        // cmp x0, #0
        _ = RankLive.Realtime.RankMatchLiveRoom.OpponentPlayer;
        if (x0 == 0) goto B37;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 != 0) goto B38;
        goto B30;

    B37:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B30;

    B38:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.LiveHealthCheckResponse>(/* … */);
        if (x8 == 0) goto B46;
        CallIndirect(x9);

    B46:
        return;

    B47:
        UnresolvedCall();
    }

    private void InitializeCore()
    {
        // Generated implementations: 2, 16 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B41;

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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;

    B6:
        CP.Realtime.MultiplayCore<object>.ClearListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B42;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B16;
        // cmp x9, x1
        if (ArmCondition.NE) goto B42;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B21;
        // cmp x9, x1
        if (ArmCondition.NE) goto B42;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B31;
        // cmp x9, x1
        if (ArmCondition.NE) goto B42;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 != 0) goto B40;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B39:

    B40:
        TailCall(Unresolved);

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B43:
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        RankLive.Realtime.LiveMatchMaker.Disconnect(/* … */);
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

    public void Send(Request<LiveMatchMakeDefine.MessageId> request, bool isReliable = false)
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
        if (x20 == 0) goto B44;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        // cmp x9, x8
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B49;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        goto B51;

    B10:
        TailCall(Sekai.RankLive.Realtime.LiveMatchMaker.HandleHealthCheckRequest);

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B13:
        if (w8 == 0) goto B32;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        CP.LogUtility.LogError(/* … */);

    B19:
        return;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (x23 == 0) goto B39;
        if (x19 != 0) goto B40;
        goto B44;

    B51:
        if (x23 == 0) goto B34;
        goto B35;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B34:

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B19;
        CallIndirect(x9);
        return;

    B39:
        if (x19 == 0) goto B44;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        TailJumpIndirect(x2);

    B44:
        UnresolvedCall();
    }

    private MultiplayCore get_Core()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SingletonMonoBehaviour<object>.get_Instance);
    }

    public Action<ResponseStatus, Response<LiveMatchMakeDefine.MessageId>> get_Response()
    {
        return Result();
    }

    public void set_Response(Action<ResponseStatus, Response<LiveMatchMakeDefine.MessageId>> value)
    {
        TailCall(Unresolved);
    }

}
