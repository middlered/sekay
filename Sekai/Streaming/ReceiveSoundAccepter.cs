// Sekai.Streaming.ReceiveSoundAccepter
namespace Sekai.Streaming;

class ReceiveSoundAccepter
{
    public ReceiveSoundAccepter()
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
        UnresolvedCall();
        CallConstructor<Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool Accept(StreamingData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        if (w8 == 0) goto B6;
        // cmp x21, x22
        if (ArmCondition.EQ) goto B7;

    B5:
        // cmp x21, x22
        return Result();

    B6:
        UnresolvedCall();
        // cmp x21, x22
        if (ArmCondition.NE) goto B5;

    B7:
        // cmp w10, w9
        if (ArmCondition.HS) goto B9;
        goto B10;

    B9:
        // cmp x8, x0

    B10:
        CallIndirect(x9);
        // cmp x21, x22
        return Result();

    B11:
        UnresolvedCall();
    }

    protected virtual bool AcceptSound(SoundData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Streaming.ReceiveUtility.UpdateTimeStamp(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Streaming.SoundDataCache.GetCache(/* … */);
        if (x20 == 0) goto B13;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool CalcPlayTime(ReceiveSoundAccepter.PlayInfo info, ref double startTime, ref double endTime, double dspTime)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.Streaming.ReceiveSoundAccepter.CalcPlayTime);

    B2:
        UnresolvedCall();
    }

    private bool CalcPlayTime(SoundData sound, ref double startTime, ref double endTime, double dspTime)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.Streaming.ReceiveSoundAccepter.CalcPlayTime);

    B2:
        UnresolvedCall();
    }

    private bool CalcPlayTime(int sequenceNo, long targetTime, int samplingDataLength, int samplingRate, ref double startTime, ref double endTime, double dspTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        Streaming.RealTimeLiveTimeManager.TicksToSecond(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        // fcmp s1, s2
        if (ArmCondition.LE) goto B11;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        goto B12;

    B9:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B11:

    B12:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // fcmp d0, d8
        return Result();

    B14:
        UnresolvedCall();
    }

    private void CheckSchedule()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.AudioSettings.dspTime;
        if (x0 == 0) goto B14;

    B4:
        // cmp w8, #0
        if (ArmCondition.LE) goto B15;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Peek(/* … */);
        if (x22 == 0) goto B14;
        // fcmp d0, d9
        if (ArmCondition.LT) goto B15;
        if (x0 == 0) goto B9;
        UnityEngine.AudioSource.Stop(/* … */);

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x22 == 0) goto B14;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x0 != 0) goto B4;

    B14:
        UnresolvedCall();

    B15:
        return;
    }

    private ReceiveSoundAccepter.PlayInfo GetPlayInfoCache(SoundData sound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B6;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x0 == 0) goto B7;

    B5:
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        CallConstructor<Streaming.ReceiveSoundAccepter.PlayInfo>(/* … */);
        if (x0 != 0) goto B5;

    B7:
        UnresolvedCall();
    }

    public void OnChangedApplicationPause(bool pause)
    {
        if ((w1 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.Streaming.ReceiveSoundAccepter.UpdatePlaySchedule);
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Streaming.ReceiveSoundAccepter.ReleaseAll);
    }

    public void OnPause(bool pause)
    {
        if ((w1 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.Streaming.ReceiveSoundAccepter.UpdatePlaySchedule);
    }

    public void OnReset()
    {
        TailCall(Sekai.Streaming.ReceiveSoundAccepter.ReleaseAll);
    }

    private void ReleaseAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Streaming.ReceiveSoundAccepter.StopAllSource(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        _ = System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (x0 == 0) goto B18;
        Streaming.ReceiveSoundAccepter.PlayInfo.Dispose(/* … */);
        goto B4;

    B7:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B8:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        _ = System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (x0 == 0) goto B19;
        Streaming.ReceiveSoundAccepter.PlayInfo.Dispose(/* … */);
        goto B11;

    B14:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B21;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.RestoreCacheAll(/* … */);
        return;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
        goto B25;
        goto B30;
        goto B25;
        goto B30;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        goto B32;

    B29:
        UnresolvedCall();
        goto B34;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B8;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RestorePlayInfoCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x19 == 0) goto B5;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void SetVolume(float volume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s8, s0
        // fcmp s8, #0.0
        if (x0 == 0) goto B28;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        _ = System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (x26 == 0) goto B23;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B25;
        UnityEngine.AudioSource.set_volume(/* … */);
        goto B4;

    B11:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B12:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        _ = System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (x20 == 0) goto B24;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x0 == 0) goto B26;
        UnityEngine.AudioSource.set_volume(/* … */);
        goto B14;

    B21:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B27;

    B24:
        UnresolvedCall();
        goto B27;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
        goto B40;
        goto B44;
        goto B40;
        goto B40;
        goto B44;
        goto B44;
        goto B40;
        goto B40;
        goto B40;
        goto B44;
        goto B44;
        goto B44;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B48;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool SetupSubscribeAccepter()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

    private void StopAllSource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;

    B4:
        // cmp w8, #0
        if (ArmCondition.LE) goto B11;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B8;
        UnityEngine.AudioSource.Stop(/* … */);

    B8:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x0 != 0) goto B4;
        goto B14;

    B11:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B8;

    B7:
        _ = Streaming.RealTimeLiveTimeManager.IsPause;
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B8:
        UnresolvedCall();
        _ = Streaming.RealTimeLiveTimeManager.IsPause;
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        Streaming.ReceiveSoundAccepter.CheckSchedule(/* … */);
        TailCall(Sekai.Streaming.ReceiveSoundAccepter.UpdateSound);
    }

    private void UpdatePlaySchedule()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = UnityEngine.AudioSettings.dspTime;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        _ = System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (x23 == 0) goto B15;
        if (x0 == 0) goto B9;
        UnityEngine.AudioSource.Stop(/* … */);

    B9:
        Streaming.ReceiveSoundAccepter.CalcPlayTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B16;
        UnityEngine.AudioSource.PlayScheduled(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.AudioSource.SetScheduledEndTime(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        Streaming.ReceiveSoundAccepter.CheckSchedule(/* … */);
        return;

    B15:
        UnresolvedCall();
        goto B17;

    B16:
        UnresolvedCall();

    B17:

    B18:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool UpdateSound(SoundData sound)
    {
        _ = UnityEngine.AudioSettings.dspTime;
        if (x19 == 0) goto B5;
        Streaming.ReceiveSoundAccepter.CalcPlayTime(/* … */);
        if (w0 == 0) goto B4;
        Streaming.ReceiveSoundAccepter.GetPlayInfoCache(/* … */);
        if (x0 == 0) goto B5;
        Streaming.ReceiveSoundAccepter.PlayInfo.SetSound(/* … */);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private void UpdateSound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B16;
        TailCall(Sekai.Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.RestoreCacheAll);

    B5:
        goto B8;

    B6:
        if (w8 == 0) goto B14;
        Streaming.SoundDataCache.RestoreCache(/* … */);
        if ((w22 & (1UL << 0)) != 0) goto B15;

    B8:
        if (x0 == 0) goto B16;
        _ = Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Count;
        // cmp w0, #0
        if (ArmCondition.LE) goto B15;
        if (x0 == 0) goto B16;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x21 == 0) goto B16;
        Streaming.ReceiveSoundAccepter.UpdateSound(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B14:
        UnresolvedCall();
        Streaming.SoundDataCache.RestoreCache(/* … */);
        if ((w22 & (1UL << 0)) == 0) goto B8;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public string get_AccepterName()
    {
        return Result();
    }

    public bool get_IsMute()
    {
        return Result();
    }

    private void set_AccepterName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsMute(bool value)
    {
        return;
    }

}
