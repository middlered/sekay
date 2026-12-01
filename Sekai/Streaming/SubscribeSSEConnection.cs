// Sekai.Streaming.SubscribeSSEConnection
namespace Sekai.Streaming;

class SubscribeSSEConnection
{
    public SubscribeSSEConnection(SubscribeSSEReceiver receiver)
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
        CallConstructor<CP.ExpandableByteBuffer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Ionic.Zlib.ZlibCodec>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.ExpandableByteBuffer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.ExpandableByteBuffer>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<SSEMessageDecoder>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if (x0 == 0) goto B8;
        SSEMessageDecoder.StartWait(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        Streaming.SubscribeSSEConnection.InitializeZlib(/* … */);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void AcceptReceiveData(byte[] data, int length, string id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B9;
        // cmp x9, x0
        if (ArmCondition.EQ) goto B8;

    B7:
        return;

    B8:
        TailCall(Sekai.Streaming.SubscribeSSEReceiver.AcceptReceiveData);

    B9:
        UnresolvedCall();
    }

    public UniTask BeginWebRequest(string targetAddress)
    {
        // Async MoveNext: 1392 bytes, 82 blocks, 33 conditional branches.
        // Async call: Sekai.Streaming.RealTimeLiveTimeManager.get_Ticks x1
        // Async call: Sekai.Streaming.SubscribeSSEConnection.EndConnect x6
        // Async call: Sekai.Streaming.SubscribeSSEConnection.FailedToConnect x2
        // Async call: System.AsyncCallback..ctor x1
        // Async call: System.Net.WebRequest.Create x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Debug.LogError x1
        // Generated implementations: 3, 2132 bytes total.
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

    public void CancelConnect()
    {
        TailCall(Sekai.Streaming.SubscribeSSEConnection.EndConnect);
    }

    private void ConnectionDied(Stream stream)
    {
        if (x1 == 0) goto B11;
        CallIndirect(x9);

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x19 == 0) goto B10;
        // cmp x8, x20
        if (ArmCondition.EQ) goto B6;

    B3:
        return;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Streaming.SubscribeSSEReceiver.set_ReconnectFlag(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void EndConnect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B10;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if (x0 == 0) goto B10;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if (x0 == 0) goto B10;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void EndRead(Stream stream)
    {
        if (x1 == 0) goto B7;
        CallIndirect(x9);

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Streaming.SubscribeSSEReceiver.EndRead);

    B6:
        UnresolvedCall();
    }

    private void FailedToConnect()
    {
        if (x19 == 0) goto B4;
        // cmp x8, x0
        // ccmp x8, #0, #4, eq
        if (ArmCondition.EQ) goto B8;
        Streaming.SubscribeSSEConnection.EndConnect(/* … */);
        UnresolvedCall();

    B8:
        TailCall(Sekai.Streaming.SubscribeSSEConnection.EndConnect);

    B4:
        UnresolvedCall();
    }

    private int InflateBuffer(byte[] deflated, int deflatedLength)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B47;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Append(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B28;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);

    B9:
        if (x0 == 0) goto B21;
        if (w8 != 0) goto B12;
        if (w8 != 0) goto B19;

    B12:
        Ionic.Zlib.ZlibCodec.Inflate(/* … */);
        if (w0 != 0) goto B17;
        if (x8 == 0) goto B22;
        // cmp w3, #1
        if (ArmCondition.LT) goto B19;
        if (x0 == 0) goto B23;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);
        goto B9;

    B17:
        if (x0 == 0) goto B29;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);

    B19:
        if (x8 == 0) goto B47;
        return Result();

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

    B27:
        UnresolvedCall();
        goto B49;

    B28:
        UnresolvedCall();
        goto B49;

    B29:
        UnresolvedCall();
        goto B49;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B48;
        UnresolvedCall();
        if (x20 == 0) goto B47;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool InitializeZlib()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        if (x0 != 0) goto B14;
        goto B13;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();
        CallConstructor<Ionic.Zlib.ZlibCodec>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B14:
        Ionic.Zlib.ZlibCodec.InitializeInflate(/* … */);
        if (w0 == 0) goto B16;
        // cmp w0, #0
        return Result();

    B16:
        if (x0 == 0) goto B13;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if (x0 == 0) goto B13;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        // cmp w0, #0
        return Result();

    B13:
        UnresolvedCall();
    }

    public bool IsAlreadyReceived(string id)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B7:
        UnresolvedCall();
    }

    private UniTask ReadAsync(Stream stream)
    {
        // Async MoveNext: 2096 bytes, 161 blocks, 73 conditional branches.
        // Async call: Sekai.Streaming.RealTimeLiveTimeManager.get_Ticks x1
        // Async call: Sekai.Streaming.SubscribeSSEConnection.ConnectionDied x1
        // Async call: Sekai.Streaming.SubscribeSSEConnection.EndRead x3
        // Async call: Sekai.Streaming.SubscribeSSEConnection.InflateBuffer x1
        // Async call: Sekai.Streaming.SubscribeSSEConnection.SetReadData x2
        // Async call: Sekai.Streaming.SubscribeSSEReceiver.EndRead x3
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.IO.Stream.ReadAsync x1
        // Async call: System.String.Contains x1
        // Generated implementations: 2, 2108 bytes total.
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

    private void SetDeflatedReadData(byte[] readBuffer, int bufferLength)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        Streaming.SubscribeSSEConnection.InflateBuffer(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        if (x8 == 0) goto B6;
        TailCall(Sekai.Streaming.SubscribeSSEConnection.SetReadData);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetForceEnd(string message)
    {
        return;
    }

    private void SetReadData(byte[] readBuffer, int bufferLength)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);
        if (x8 == 0) goto B11;
        if (x1 == 0) goto B11;
        // cmp w8, w9
        if (ArmCondition.HS) goto B12;
        // cmp w8, #0xd
        // ccmp w8, #0xa, #4, ne
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B11;
        SSEMessageDecoder.Decode(/* … */);
        if (x0 == 0) goto B11;
        TailCall(CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind);

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void UpdateLastResponseTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (x20 == 0) goto B7;

    B3:
        // cmp x8, x19
        if (ArmCondition.EQ) goto B8;
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (x20 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public long get_CurrentTime()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_RetryInterval()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_CurrentTime(long value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void set_RetryInterval(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
