// Sekai.SuperVirtualLive.MultiplayControllerBase
namespace Sekai.SuperVirtualLive;

class MultiplayControllerBase
{
    public MultiplayControllerBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void AfterRejoin()
    {
        return;
    }

    protected virtual void Awake()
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
        _ = ClientConfig.VirtualLive.TerminateReconnectCount;
        _ = ClientConfig.VirtualLive.TerminateReconnectInterval;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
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
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.LT) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<CP.Realtime.ActionLogger>(/* … */);
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    public IEnumerator CheckConnectionStatus(Action onChecked)
    {
        // Generated implementations: 7, 896 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected void CloseReconnectingDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public virtual void Destroy(bool deleteStorageCache = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B25;
        CP.Realtime.MultiplayCore<object>.ClearListener(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Destroy(/* … */);

    B16:
        if ((w20 & (1UL << 0)) == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B51:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        TemporaryCacheDataUtility.Delete<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B24;
        CP.Realtime.ActionLogger.Destroy(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B40;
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
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        TailCall(CP.LogUtility.LogException);

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void Disconnect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected void ErrorDisconnectExitRoom()
    {
        SuperVirtualLive.MultiplayControllerBase.StopRejoin(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        CallIndirect(x9);
        TailCall(Unresolved);
    }

    public void ExecuteOffline()
    {
        SuperVirtualLive.MultiplayControllerBase.ShowOfflineDialog(/* … */);
        return;
    }

    public UniTask ExitRoom()
    {
        // Async MoveNext: 1100 bytes, 63 blocks, 26 conditional branches.
        // Generated implementations: 2, 1112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ForceExitRoom()
    {
        CallIndirect(x9);
        SuperVirtualLive.MultiplayControllerBase.StopRejoin(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        CallIndirect(x9);
        TailCall(Unresolved);
    }

    public UniTask LeaveRoomAsync()
    {
        // Async MoveNext: 1528 bytes, 89 blocks, 38 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1632 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if ((w1 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B6;
        // cmp w9, #1
        if (ArmCondition.LT) goto B5;
        TailCall(Unresolved);

    B4:
        _ = UnityEngine.Time.realtimeSinceStartup;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected virtual void OnConnectFailed()
    {
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.ShowDisconnectErrorDialog);
    }

    protected virtual void OnConnected()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected virtual void OnDisconnected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B1:
        // cmp w8, #4
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.StartRejoin);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;
    }

    protected virtual void OnErrorDisconnected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x0 == 0) goto B7;
        _ = CP.Realtime.MultiplayCore<object>.ProtocolErrorReason;
        if (x20 == 0) goto B7;
        CP.Realtime.ActionLogger.Log(/* … */);
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.StartRejoin);

    B7:
        UnresolvedCall();
    }

    private void OnErrorForceTermination()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #5
        // ccmp w8, #0, #4, ne
        if (ArmCondition.NE) goto B13;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B13;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x20 == 0) goto B27;
        // cmp w21, w8
        if (ArmCondition.HS) goto B26;
        if (x12 == 0) goto B27;
        // cmp w11, #1
        if (ArmCondition.LT) goto B34;

    B31:
        // cmp w14, w10
        if (ArmCondition.HS) goto B26;
        // cmp w13, w10
        if (ArmCondition.HS) goto B26;
        if (ArmCondition.NE) goto B31;
        // fcmp s0, #0.0
        if (ArmCondition.MI) goto B13;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B14;

    B13:
        return;

    B34:
        // fcmp s0, s1
        if (ArmCondition.HI) goto B13;

    B14:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.StartRejoin);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    private void OnException(MultiplayCoreConst.ExceptionStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B7;
        if (w20 != 0) goto B11;
        if (x0 == 0) goto B12;
        CP.Realtime.ActionLogger.Log(/* … */);
        if (x0 == 0) goto B12;
        CP.Realtime.MultiplayCore<object>.DestroyModules(/* … */);
        goto B10;

    B7:
        if (x0 == 0) goto B12;
        CP.Realtime.ActionLogger.Log(/* … */);
        if (x0 == 0) goto B12;
        CP.Realtime.MultiplayCore<object>.ForceShutdown(/* … */);

    B10:
        TailJumpIndirect(x2);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected virtual void OnOffline()
    {
        // cmp w8, #4
        if (ArmCondition.EQ) goto B2;

    B2:
        return;
    }

    private void OnRejoinRoom()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailJumpIndirect(x2);
    }

    private void OnRejoinRoomFailed()
    {
        return;
    }

    protected IEnumerator Rejoin()
    {
        // Generated implementations: 7, 1264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected void SaveConnectData()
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

    B2:
        if (x0 == 0) goto B37;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B137;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B128;
        UnresolvedCall();

    B128:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B42;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B43;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B45;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B46;
        if (x0 == 0) goto B47;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B50;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B53;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B133;
        if (x8 == 0) goto B54;
        // cmp w8, #4
        if (ArmCondition.NE) goto B133;
        if (w8 != 0) goto B130;
        UnresolvedCall();

    B130:
        StreamingLive.Utility.StreamingLiveUtility.HasLiveTicket(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B134;

    B131:
        if (w8 != 0) goto B136;
        goto B135;

    B133:
        if ((w8 & (1UL << 0)) != 0) goto B131;

    B134:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B136;

    B135:
        UnresolvedCall();

    B136:
        TemporaryCacheDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B137:
        return;

    B37:
        UnresolvedCall();
        goto B89;

    B38:
        UnresolvedCall();
        goto B89;

    B39:
        UnresolvedCall();
        goto B89;

    B40:
        UnresolvedCall();
        goto B89;

    B41:
        UnresolvedCall();
        goto B89;

    B42:
        UnresolvedCall();
        goto B89;

    B43:
        UnresolvedCall();
        goto B89;

    B44:
        UnresolvedCall();
        goto B89;

    B45:
        UnresolvedCall();
        goto B89;

    B46:
        UnresolvedCall();
        goto B89;

    B47:
        UnresolvedCall();
        goto B89;

    B48:
        UnresolvedCall();
        goto B89;

    B49:
        UnresolvedCall();
        goto B89;

    B50:
        UnresolvedCall();
        goto B89;

    B51:
        UnresolvedCall();
        goto B89;

    B52:
        UnresolvedCall();
        goto B89;

    B53:
        UnresolvedCall();
        goto B89;

    B54:
        UnresolvedCall();
        goto B89;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B138;
        UnresolvedCall();

    B138:
        CP.LogUtility.LogException(/* … */);
        return;

    B88:
        UnresolvedCall();
        UnresolvedCall();

    B89:
        UnresolvedCall();

    B90:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ShowDisconnectErrorDialog()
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

    B2:
        SuperVirtualLive.MultiplayControllerBase.StopRejoin(/* … */);
        CallIndirect(x9);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B16;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B6:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B17;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        CP.Realtime.ActionLogger.GetAllCodeText(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B16;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B17;
        CP.Realtime.ActionLogger.GetAllCodeText(/* … */);
        System.String.Format(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.Common1ButtonDialog.SetMessageBodyText);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void ShowOfflineDialog()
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
        SuperVirtualLive.MultiplayControllerBase.StopRejoin(/* … */);
        CallIndirect(x9);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B10;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B15:
        return;

    B10:
        UnresolvedCall();
    }

    protected void ShowReconnectingDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.CloseCommonWebviewDialog(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B15;
        CP.Realtime.ActionLogger.GetAllCodeText(/* … */);
        System.String.Format(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        ReconnectSubWindowDialog.Setup(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    protected void StartRejoin()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B28:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B30;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B10:
        if (x8 == 0) goto B31;

    B11:
        return;

    B31:
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w8 == 0) goto B17;

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B34;
        goto B22;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B25;
        LiveTransitioner.Destroy(/* … */);

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B25:
        UnresolvedCall();
    }

    protected void StopRejoin()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();

    B8:
        CP.SystemUtility.StopCoroutine(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        UnresolvedCall();

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected virtual void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B6;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B6;
        SuperVirtualLive.MultiplayControllerBase.SaveConnectData(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public MultiplayCore get_Core()
    {
        return Result();
    }

    public MultiplayControllerBase.RejoinStatus get_CurrentRejoinStatus()
    {
        return Result();
    }

    public VirtualLiveMatchingStep get_CurrentStep()
    {
        return Result();
    }

    public ActionLogger get_ErrorLogger()
    {
        return Result();
    }

    public bool get_IsDisconnected()
    {
        // cmp w8, #4
        return Result();
    }

    public bool get_IsRejoining()
    {
        // cmp w8, #4
        return Result();
    }

    public bool get_IsServerOffline()
    {
        return Result();
    }

    public Action get_OnDisconnectExit()
    {
        return Result();
    }

    public Action get_OnRejoinCompleted()
    {
        return Result();
    }

    public void set_CurrentStep(VirtualLiveMatchingStep value)
    {
        return;
    }

    protected void set_IsServerOffline(bool value)
    {
        return;
    }

    public void set_OnDisconnectExit(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRejoinCompleted(Action value)
    {
        TailCall(Unresolved);
    }

}
