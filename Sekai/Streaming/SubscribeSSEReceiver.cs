// Sekai.Streaming.SubscribeSSEReceiver
namespace Sekai.Streaming;

class SubscribeSSEReceiver
{
    public SubscribeSSEReceiver()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AcceptReceiveData(SubscribeSSEConnection connection, byte[] data, int length, string id)
    {
        // cmp x8, x1
        if (ArmCondition.NE) goto B5;
        Streaming.SubscribeSSEReceiver.AcceptReceiveData(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B8;

    B5:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B5;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AcceptReceiveData(byte[] data, int length, string id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B30;
        Streaming.SubscribeDecoder.Decode(/* … */);
        if (x0 == 0) goto B5;
        if (x23 == 0) goto B22;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);

    B22:
        if (x19 == 0) goto B30;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        return;

    B30:
        UnresolvedCall();
    }

    private UniTask BeginWebRequestAsync()
    {
        // Async MoveNext: 1596 bytes, 93 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToMainThread x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Streaming.SubscribeSSEConnection..ctor x1
        // Async call: Sekai.Streaming.SubscribeSSEConnection.EndConnect x1
        // Async call: Sekai.Streaming.SubscribeSSEReceiver.GetTargetAddress x1
        // Async call: Sekai.Streaming.SubscribeSSEReceiver.set_ReconnectFlag x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 2, 1608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool CanConnectNetwork()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.internetReachability;
        // cmp w0, #0
        return Result();
    }

    private void CheckNetworkConnection()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        _ = UnityEngine.Application.internetReachability;
        // cmp w0, #0
        if (w0 == 0) goto B8;
        goto B24;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = UnityEngine.Application.internetReachability;
        // cmp w0, #0
        if (w0 != 0) goto B24;

    B8:
        // cmp w8, w21
        if (ArmCondition.EQ) goto B24;
        if (x0 == 0) goto B24;
        Streaming.SubscribeSSEConnection.EndConnect(/* … */);
        UnresolvedCall();

    B24:
        _ = UnityEngine.Time.time;
        // fcmp s1, s0
        if (ArmCondition.GT) goto B12;
        _ = Streaming.SubscribeSSEReceiver.ReconnectFlag;
        if ((w0 & (1UL << 0)) == 0) goto B28;
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.EQ) goto B35;
        goto B37;

    B28:
        UnresolvedCall();
        if ((w20 & (1UL << 0)) != 0) goto B31;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (w8 == 0) goto B33;
        TimeUtil.TicksToSec(/* … */);
        // fcmp s0, s1
        if (ArmCondition.GE) goto B34;

    B31:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.EQ) goto B35;
        goto B37;

    B33:
        UnresolvedCall();
        TimeUtil.TicksToSec(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LT) goto B31;

    B34:
        Streaming.SubscribeSSEReceiver.set_ReconnectFlag(/* … */);
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.NE) goto B37;

    B35:
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B37;
        UnresolvedCall();

    B37:
        if (w21 == 0) goto B12;
        TailCall(Sekai.Streaming.SubscribeSSEReceiver.TryReconnect);

    B12:
        return;
    }

    public void ConnectionDied(SubscribeSSEConnection connection, string address)
    {
        // cmp x8, x1
        if (ArmCondition.EQ) goto B7;
        return;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Streaming.SubscribeSSEReceiver.set_ReconnectFlag(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void EndRead(SubscribeSSEConnection connection, SSEMessageDecoder decoder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp x8, x21
        if (ArmCondition.EQ) goto B4;
        return;

    B4:
        UnresolvedCall();
        if (x20 == 0) goto B16;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Max(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B11;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private string GetTargetAddress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();

    B20:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B21:
        return Result();

    B3:
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B7:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;
        goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        TailCall(System.String.Concat);

    B15:
        // cmn w20, #1
        if (ArmCondition.EQ) goto B18;
        Streaming.SubscribeSSEReceiver.GetTargetAddress(/* … */);
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    private string GetTargetAddress(int subKeyIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;

    B11:
        System.String.Concat(/* … */);
        return Result();
    }

    private string GetTargetAddress(string address)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailCall(System.String.Concat);

    B4:
        return Result();
    }

    public bool IsAlreadyReceived(string id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B4:
        UnresolvedCall();
    }

    public void OnChangedApplicationPause(bool pause)
    {
        // cmp w9, #1
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (x8 == 0) goto B8;
        Streaming.SubscribeSSEConnection.EndConnect(/* … */);
        TailCall(Unresolved);

    B8:
        return;
    }

    private void OnDisable()
    {
        if (x0 == 0) goto B2;
        Streaming.SubscribeSSEConnection.EndConnect(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    public void OnFailedToConnect(SubscribeSSEConnection connection)
    {
        // cmp x8, x1
        if (ArmCondition.EQ) goto B8;

    B7:
        return;

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        Streaming.SubscribeSSEConnection.EndConnect(/* … */);
        TailCall(Unresolved);
    }

    public void ResetSubKeyStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private IEnumerator RestartReceiveAsync(float delay)
    {
        // Generated implementations: 6, 344 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void SetAddress(string address)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B5:
        if (w8 == 0) goto B14;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B18:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B14:
        UnresolvedCall();
        goto B6;
    }

    private void SetInvalidSubKeyStatus(int subKeyIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public bool SetupReceiver(ISubscribeAccepter accepter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = UnityEngine.Application.internetReachability;
        // cmp w0, #0
        if (w0 != 0) goto B10;
        // cmp w8, w23
        if (ArmCondition.EQ) goto B10;
        if (x0 == 0) goto B10;
        Streaming.SubscribeSSEConnection.EndConnect(/* … */);
        UnresolvedCall();

    B10:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B12:
        if (w8 == 0) goto B17;

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;
        goto B32;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B16:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B32;

    B18:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B22;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        Streaming.SubscribeSSEReceiver.set_ReconnectFlag(/* … */);

    B21:
        return Result();

    B22:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B25:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B25;

    B27:
        Streaming.SubscribeSSEReceiver.StartReceive(/* … */);
        return Result();

    B28:
        UnresolvedCall();
    }

    private void StartReceive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        if (x8 == 0) goto B3;

    B1:
        return;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B7;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void StopReceive()
    {
        if (x0 == 0) goto B2;
        Streaming.SubscribeSSEConnection.EndConnect(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    private void TryReconnect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B15;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B3:
        return;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        Streaming.SubscribeSSEReceiver.set_ReconnectFlag(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        if ((w8 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        TailCall(Sekai.Streaming.SubscribeSSEReceiver.CheckNetworkConnection);
    }

    public void UpdateLastResponseTime(SubscribeSSEConnection connection, long ticks)
    {
        // cmp x8, x1
        if (ArmCondition.EQ) goto B2;
        return;

    B2:
        return;
    }

    public bool get_Aborted()
    {
        return Result();
    }

    public bool get_ArchiveReceiver()
    {
        return Result();
    }

    public long get_CurrentTime()
    {
        return Result();
    }

    public bool get_Deflate()
    {
        return Result();
    }

    private bool get_IsApplicationPause()
    {
        return Result();
    }

    public long get_LastResponseTime()
    {
        return Result();
    }

    public int get_MaxDataLength()
    {
        return Result();
    }

    private bool get_NetworkConnectionFlag()
    {
        return Result();
    }

    private bool get_ReconnectFlag()
    {
        System.Threading.Monitor.Enter(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B1:
        System.Threading.Monitor.Exit(/* … */);

    B2:
        if (x19 != 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B1;
        goto B2;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public IReplayRecorder get_Recorder()
    {
        return Result();
    }

    public int get_RetryInterval()
    {
        return Result();
    }

    public int get_TotalDataLength()
    {
        return Result();
    }

    private void set_Aborted(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        if (w19 == 0) goto B2;
        Streaming.SubscribeSSEReceiver.set_ReconnectFlag(/* … */);

    B2:
        return;
    }

    public void set_CurrentTime(long value)
    {
        return;
    }

    private void set_IsApplicationPause(bool value)
    {
        return;
    }

    public void set_LastResponseTime(long value)
    {
        return;
    }

    private void set_MaxDataLength(int value)
    {
        return;
    }

    private void set_NetworkConnectionFlag(bool value)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B10;
        if ((w1 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B9;
        Streaming.SubscribeSSEConnection.EndConnect(/* … */);
        UnresolvedCall();

    B9:

    B10:
        return;
    }

    private void set_ReconnectFlag(bool value)
    {
        System.Threading.Monitor.Enter(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B1:
        System.Threading.Monitor.Exit(/* … */);

    B2:
        if (x19 != 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B1;
        goto B2;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void set_Recorder(IReplayRecorder value)
    {
        TailCall(Unresolved);
    }

    public void set_RetryInterval(int value)
    {
        return;
    }

    private void set_TotalDataLength(int value)
    {
        return;
    }

}
