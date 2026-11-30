// Sekai.Mysekai.Multi.MatchingController
namespace Sekai.Mysekai.Multi;

class MatchingController
{
    public MatchingController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void BootInitialize()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        CP.Realtime.MultiplayCore<object>.DetachRoomModule(/* … */);
        if (x0 == 0) goto B19;
        CP.Realtime.MultiplayCore<object>.DetachGroupModuleAll(/* … */);
        if (x0 == 0) goto B19;
        CP.Realtime.MultiplayCore<object>.ClearListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B19;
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

    public void CancelMatching()
    {
        return;
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B9;
        TailCall(UnityEngine.Object.Destroy);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void Disconnect()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public static MatchingController GetOrCreateInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B12;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B8:
        if (w8 == 0) goto B11;
        if (x8 != 0) goto B18;
        goto B12;

    B11:
        UnresolvedCall();
        if (x8 != 0) goto B18;

    B12:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (w8 == 0) goto B19;
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if (w8 == 0) goto B20;

    B18:
        return Result();

    B19:
        UnresolvedCall();
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if (w8 != 0) goto B18;

    B20:
        UnresolvedCall();
        goto B18;

    B21:
        UnresolvedCall();
    }

    private void JoinError()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B9;
        CallIndirect(x9);

    B6:
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnAuthFinish(bool isSuccess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        if (w8 == 0) goto B8;
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 != 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B7;

    B9:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        Mysekai.Multi.MatchingController.Destroy(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    protected void OnConnectFailed()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected void OnConnected()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B3;
        if (x0 == 0) goto B10;
        if (w8 != 0) goto B3;
        Mysekai.MatchingRoom.JoinOrCreateRoom(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    protected void OnDisconnected()
    {
        return;
    }

    protected void OnErrorDisconnected()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnException(MultiplayCoreConst.ExceptionStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CP.Realtime.MultiplayCore<object>.ForceShutdown(/* … */);
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected void OnOffline()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    private UniTask<bool> ReadyConnection()
    {
        // Async MoveNext: 1116 bytes, 63 blocks, 26 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.get_IsConnected x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 3, 1300 bytes total.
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

    public UniTask StartComeback(Action onJoined, Action onError)
    {
        // Async MoveNext: 1128 bytes, 57 blocks, 20 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.AttachRoomModule x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Async call: Sekai.MultiplayCore.Connect x1
        // Async call: Sekai.Mysekai.MatchingRoom..ctor x1
        // Async call: Sekai.Mysekai.Multi.MatchingController.ReadyConnection x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1140 bytes total.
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

    public UniTask StartSelectRoomMatching(string roomId, bool isSolo, Action onJoined, Action onError, CancellationToken ctx)
    {
        // Async MoveNext: 1460 bytes, 77 blocks, 27 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.AttachRoomModule x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Async call: Sekai.MultiplayCore.Connect x1
        // Async call: Sekai.Mysekai.MatchingRoom..ctor x1
        // Async call: Sekai.Mysekai.MatchingRoom.SetupJoinMysekai x1
        // Async call: Sekai.Mysekai.Multi.MatchingController.Destroy x1
        // Async call: Sekai.Mysekai.Multi.MatchingController.ReadyConnection x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

    public CancellationToken get_Ctx()
    {
        return Result();
    }

    private bool get_DoMatchingCancel()
    {
        return Result();
    }

    public static bool get_Exsits()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B6;
        TailCall(UnityEngine.Object.op_Inequality);

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static MatchingController get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public Action get_OnError()
    {
        return Result();
    }

    public MatchingRoom get_Room()
    {
        return Result();
    }

    protected void set_Ctx(CancellationToken value)
    {
        TailCall(Unresolved);
    }

    private void set_DoMatchingCancel(bool value)
    {
        return;
    }

    protected static void set_Instance(MatchingController value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public void set_OnError(Action value)
    {
        TailCall(Unresolved);
    }

}
