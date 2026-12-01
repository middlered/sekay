// Sekai.Streaming.SubscribeReplayPlayer
namespace Sekai.Streaming;

class SubscribeReplayPlayer
{
    public SubscribeReplayPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Add(ReplayFrameDataCache cache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private IEnumerator AutoStartAsync()
    {
        // Generated implementations: 6, 1140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadAllFramesAsync()
    {
        // Generated implementations: 7, 432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadAsync(ArchiveFileLoader loader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadFinishPreDataAsync()
    {
        // Generated implementations: 6, 252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public IEnumerator LoadFromAssetbundleAsync(string assetBundleName, Action<bool> onFinished)
    {
        // Generated implementations: 6, 700 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IEnumerator LoadFromLocalAsync(string targetName, Action<bool> onFinished)
    {
        // Generated implementations: 6, 644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IEnumerator LoadFromRemoteAsync(string subKey, string remoteAddress, bool enableCache, Action<bool> onFinished)
    {
        // Generated implementations: 6, 820 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadHeaderAsync()
    {
        // Generated implementations: 6, 276 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadPreDataAsync()
    {
        // Generated implementations: 8, 688 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void OnChangedApplicationPause(bool pause)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B21;
        if (x8 == 0) goto B20;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Streaming.SubscribeReplayPlayer.set_Pause(/* … */);
        return;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        Streaming.SubscribeReplayPlayer.set_Pause(/* … */);

    B12:
        if (x21 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B19;

    B17:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;

    B19:
        Streaming.SubscribeReplayPlayer.UpdateCurrentIndex(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Streaming.SubscribeReplayPlayer.OnEnd);
    }

    protected void OnDiskFullError(string path)
    {
        return;
    }

    private void OnEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (w8 == 0) goto B11;

    B14:
        UnresolvedCall();

    B8:
        TailCall(Sekai.Streaming.SubscribeReplayPlayer.RestoreCacheAll);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B11:
        UnresolvedCall();
        goto B14;
    }

    private void OnFinishedFrames(bool result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B12;
        if (ArmCondition.LT) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Streaming.ReplayFrameDataCache.op_Implicit(/* … */);
        if (x0 == 0) goto B12;
        goto B11;

    B10:

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnLoadedFrames(ReplayFrameDataCache cache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void OnLoadedHeader(ArchiveHeader header)
    {
        UnresolvedCall();
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    private bool OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        if (x20 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B19;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;

    B19:
        Streaming.SubscribeReplayPlayer.PlaybackNext(/* … */);

    B20:

    B21:
        return Result();
    }

    public void Playback(byte[] data, int length)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B15;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B7:
        if (x0 == 0) goto B26;
        Streaming.SubscribeDecoder.Decode(/* … */);
        if (x0 == 0) goto B15;
        if (x23 == 0) goto B18;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B17;

    B15:
        return;

    B16:

    B17:
        CallIndirect(x8);

    B18:
        if (x19 == 0) goto B26;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        TailJumpIndirect(x3);

    B26:
        UnresolvedCall();
    }

    private bool PlaybackNext()
    {
        if (x21 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;

    B11:
        Streaming.SubscribeReplayPlayer.PlaybackNext(/* … */);

    B12:
        return Result();
    }

    private bool PlaybackNext(long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        if (x8 == 0) goto B40;
        if (w8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w1 & (1UL << 31)) != 0) goto B24;
        if (x0 == 0) goto B40;
        // cmp w1, w8
        if (ArmCondition.GE) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B40;
        // cmp x8, #0
        if (x8 == 0) goto B25;

    B13:
        if (ArmCondition.GT) goto B26;
        // cmp x9, x20
        if (ArmCondition.LT) goto B39;
        if (x9 == 0) goto B40;
        Streaming.SubscribeReplayPlayer.Playback(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if ((w1 & (1UL << 31)) != 0) goto B25;
        if (x0 == 0) goto B40;
        // cmp w1, w8
        if (ArmCondition.GE) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B40;
        if (x8 != 0) goto B13;
        goto B25;

    B24:

    B25:
        return Result();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Streaming.RealTimeLiveTimeManager.TicksToSecond(/* … */);
        // fcmp s1, s0
        if (ArmCondition.HI) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();

    B31:
        if ((w1 & (1UL << 31)) != 0) goto B40;
        if (x0 == 0) goto B40;
        // cmp w1, w8
        if (ArmCondition.GE) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B40;
        if (x20 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;

    B47:
        Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.UpdateOffsetTicks(/* … */);
        goto B25;

    B39:
        Streaming.SubscribeReplayPlayer.set_Pause(/* … */);
        goto B25;

    B40:
        UnresolvedCall();
    }

    private void RestoreCacheAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B34;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B12:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        Streaming.ReplayFrameDataCache.RestoreCache(/* … */);
        goto B7;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x19 == 0) goto B25;
        UnresolvedCall();
        if (w0 == 0) goto B38;
        // cmp w2, #1
        if (ArmCondition.LT) goto B37;
        System.Array.Clear(/* … */);

    B37:
        return;

    B38:
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool SeekToSeconds(float seconds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s8, #0.0
        if (ArmCondition.MI) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtil.SecToTicks(/* … */);
        if (x20 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;

    B13:
        Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.UpdateOffsetTicks(/* … */);
        if (x21 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B21;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;

    B21:
        Streaming.SubscribeReplayPlayer.UpdateCurrentIndex(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B32;

    B24:
        UnresolvedCall();
        goto B32;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B31;
        UnresolvedCall();
        goto B22;

    B31:
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetTimer(ArchiveHeader header)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        Streaming.SubscribeReplayPlayer.SetTimer(/* … */);

    B4:
        if (x8 == 0) goto B6;
        return;

    B6:
        if (w8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if (x20 == 0) goto B18;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B20;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B18:
        UnresolvedCall();

    B19:

    B20:
        CallIndirect(x8);
        TailCall(Sekai.Streaming.SubscribeReplayPlayer.SetTimer);
    }

    private void SetTimer(long baseTime, float delayTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        if (w8 == 0) goto B10;

    B14:
        UnresolvedCall();

    B7:
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B10:
        UnresolvedCall();
        goto B14;
    }

    public bool SetupReceiver(ISubscribeAccepter accepter)
    {
        if ((w8 & (1UL << 0)) == 0) goto B49;
        UnresolvedCall();
        if (w8 == 0) goto B50;

    B48:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnresolvedCall();
        Streaming.SubscribeReplayPlayer.RestoreCacheAll(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B9:

    B10:
        return Result();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        goto B5;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B15:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B17:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B21;
        goto B33;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B33;

    B21:
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        goto B32;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B25:
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        goto B32;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 == 0) goto B36;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;

    B35:
        return Result();

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B51:
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;
        Streaming.SubscribeReplayPlayer.SwitchArchiveFileLoader(/* … */);
        if (w0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B43:
        return Result();
    }

    public bool StartPlayback()
    {
        Streaming.SubscribeReplayPlayer.SetTimer(/* … */);
        Streaming.SubscribeReplayPlayer.set_Pause(/* … */);
        if (x20 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B11:
        Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.UpdateOffsetTicks(/* … */);
        if (x23 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B31;

    B20:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;

    B31:
        if (x23 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B27;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;

    B27:
        Streaming.SubscribeReplayPlayer.UpdateCurrentIndex(/* … */);
        Streaming.SubscribeReplayPlayer.set_Pause(/* … */);
        return Result();

    B35:
        UnresolvedCall();
    }

    public bool StartPlaybackChapter(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B39;
        _ = Streaming.ArchiveHeader.ChapterCount;
        // cmp w0, w20
        if (ArmCondition.LE) goto B30;
        Streaming.SubscribeReplayPlayer.SetTimer(/* … */);
        Streaming.SubscribeReplayPlayer.set_Pause(/* … */);
        if (x0 == 0) goto B47;
        Streaming.ArchiveHeader.get_Item(/* … */);
        if (x0 == 0) goto B47;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtil.SecToTicks(/* … */);
        if (x20 == 0) goto B47;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;

    B21:
        Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.UpdateOffsetTicks(/* … */);
        if (x23 == 0) goto B47;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B43;

    B30:
        goto B39;

    B31:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;

    B43:
        Streaming.SubscribeReplayPlayer.UpdateCurrentIndex(/* … */);
        if (x23 == 0) goto B47;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B38;

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;

    B38:
        Streaming.SubscribeReplayPlayer.set_Pause(/* … */);

    B39:
        return Result();

    B47:
        UnresolvedCall();
    }

    public bool StartPlaybackSeconds(float seconds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Streaming.SubscribeReplayPlayer.SetTimer(/* … */);
        Streaming.SubscribeReplayPlayer.set_Pause(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtil.SecToTicks(/* … */);
        if (x20 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;

    B15:
        Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.UpdateOffsetTicks(/* … */);
        if (x23 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B35;

    B24:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;

    B35:
        Streaming.SubscribeReplayPlayer.UpdateCurrentIndex(/* … */);
        if (x23 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B31;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;

    B31:
        Streaming.SubscribeReplayPlayer.set_Pause(/* … */);
        return Result();

    B39:
        UnresolvedCall();
    }

    private bool SwitchArchiveFileLoader(ArchiveFileLoader loader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B13;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B6:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (w0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B13:

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private void Update()
    {
        TailCall(Sekai.Streaming.SubscribeReplayPlayer.OnUpdate);
    }

    private void UpdateCurrentIndex(long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (w22 == 0) goto B12;
        // cmp w22, #1
        if (ArmCondition.LT) goto B11;

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp x8, x20
        if (ArmCondition.GE) goto B11;
        // cmp w22, w21
        if (ArmCondition.NE) goto B6;

    B11:
        return;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public bool get_Aborted()
    {
        return Result();
    }

    public bool get_ArchiveReceiver()
    {
        return Result();
    }

    public ArchiveAssetbundleFileLoader get_AssetbundleFileLoader()
    {
        return Result();
    }

    public int get_ChapterCount()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Streaming.ArchiveHeader.get_ChapterCount);

    B2:
        return Result();
    }

    public int get_ChapterIndex()
    {
        return Result();
    }

    private ReplayFrameData get_CurrentFrame()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w1 & (1UL << 31)) != 0) goto B7;
        if (x0 == 0) goto B8;
        // cmp w1, w8
        if (ArmCondition.GE) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private int get_CurrentIndex()
    {
        return Result();
    }

    public ArchiveFileLoader get_DefaultLoader()
    {
        return Result();
    }

    public long get_EndTicks()
    {
        return Result();
    }

    public bool get_Finished()
    {
        return Result();
    }

    public ArchiveHeader get_Header()
    {
        return Result();
    }

    public bool get_IsReady()
    {
        return Result();
    }

    public ArchiveLocalFileLoader get_LocalFileLoader()
    {
        return Result();
    }

    private ReplayFrameData get_NextFrame()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w1 & (1UL << 31)) != 0) goto B7;
        if (x0 == 0) goto B8;
        // cmp w1, w8
        if (ArmCondition.GE) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public long get_OffsetTicks()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_Pause()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public IReplayRecorder get_Recorder()
    {
        return Result();
    }

    public ArchiveRemoteFileLoader get_RemoteFileLoader()
    {
        return Result();
    }

    public float get_StartSeconds()
    {
        return Result();
    }

    public long get_StartTicks()
    {
        return Result();
    }

    public string get_TargetName()
    {
        return Result();
    }

    public SubscribeReplayPlayer.RealTimeLiveReplayTimer get_Timer()
    {
        return Result();
    }

    private void set_Aborted(bool value)
    {
        return;
    }

    public void set_ChapterIndex(int value)
    {
        return;
    }

    private void set_CurrentIndex(int value)
    {
        return;
    }

    public void set_DefaultLoader(ArchiveFileLoader value)
    {
        TailCall(Unresolved);
    }

    private void set_EndTicks(long value)
    {
        return;
    }

    private void set_Finished(bool value)
    {
        return;
    }

    protected void set_IsReady(bool value)
    {
        return;
    }

    public void set_Pause(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.set_IsPause(/* … */);
        if (x21 == 0) goto B15;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B15;

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B17;

    B14:
        CallIndirect(x8);
        if (x20 != 0) goto B9;

    B15:
        return;

    B16:

    B17:
        TailJumpIndirect(x3);
    }

    public void set_Recorder(IReplayRecorder value)
    {
        TailCall(Unresolved);
    }

    public void set_StartSeconds(float value)
    {
        return;
    }

    private void set_StartTicks(long value)
    {
        return;
    }

    public void set_TargetName(string value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 12.
}
