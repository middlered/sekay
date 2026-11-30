// Sekai.Streaming.ReceiveMotionAccepter
namespace Sekai.Streaming;

class ReceiveMotionAccepter
{
    public ReceiveMotionAccepter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        // cmp x21, x8
        if (ArmCondition.EQ) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.NE) goto B5;

    B7:
        // cmp w10, w9
        if (ArmCondition.HS) goto B9;
        goto B10;

    B9:
        // cmp x8, x0

    B10:
        TailJumpIndirect(x3);

    B11:
        UnresolvedCall();
    }

    protected virtual bool AcceptMotion(MotionCaptureData motion)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        // cmp w25, #1
        if (ArmCondition.LT) goto B15;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B16;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Streaming.ReceiveUtility.UpdateTimeStamp(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Streaming.CharacterCaptureDataCache.GetCache(/* … */);
        if (x24 == 0) goto B16;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        // cmp w25, w21
        if (ArmCondition.NE) goto B5;

    B15:
        // cmp x19, #0
        return Result();

    B16:
        UnresolvedCall();
    }

    private void Cleanup(long now)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        Streaming.ReceiveMotionAccepter.Cleanup(/* … */);
        goto B6;

    B18:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Cleanup(long now, List<CharacterCaptureDataCache> list)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        if (w20 == 0) goto B18;

    B5:
        if (ArmCondition.MI) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp x8, x21
        if (ArmCondition.GE) goto B5;
        if (w20 == 0) goto B17;
        goto B13;

    B11:
        if (w8 == 0) goto B16;
        Streaming.CharacterCaptureDataCache.RestoreCache(/* … */);
        // cmp w24, w27
        if (ArmCondition.EQ) goto B17;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        goto B11;

    B16:
        UnresolvedCall();
        Streaming.CharacterCaptureDataCache.RestoreCache(/* … */);
        // cmp w24, w27
        if (ArmCondition.NE) goto B13;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveRange(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void OnChangedApplicationPause(bool pauseStatus)
    {
        return;
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Streaming.ReceiveMotionAccepter.RestoreCache);
    }

    public void OnPause(bool pause)
    {
        return;
    }

    public void OnReset()
    {
        return;
    }

    public void Play()
    {
        return;
    }

    private void Replay()
    {
        return;
    }

    private void RestoreCache()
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

    B2:
        if (x0 == 0) goto B57;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if (w8 == 0) goto B17;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B38;
        CP.ExpandableCache<__Il2CppFullySharedGenericType>.RestoreCache(/* … */);
        goto B17;

    B35:

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B4;
        goto B55;

    B38:
        UnresolvedCall();
        goto B56;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        goto B36;

    B43:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B66;

    B44:
        // cmp w19, #6
        if (ArmCondition.EQ) goto B46;
        if (w19 != 0) goto B51;

    B46:
        if (x0 == 0) goto B57;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnityEngine.Debug.Log(/* … */);
        if (x0 == 0) goto B57;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.RestoreCacheAll(/* … */);

    B51:
        return;

    B52:

    B53:
        UnresolvedCall();
        goto B64;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();
        goto B53;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B44;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool RetrieveCache(CharacterCaptureDataCache cache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x21 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        if (x0 == 0) goto B10;
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    private void RetrieveCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B8;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        Streaming.ReceiveMotionAccepter.RetrieveCache(/* … */);
        if (ArmCondition.NE) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Object.name;
        TailCall(Unresolved);

    B2:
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

    public void Stop()
    {
        return;
    }

    private void Update()
    {
        Streaming.ReceiveMotionAccepter.RetrieveCache(/* … */);
        TailCall(Sekai.Streaming.ReceiveMotionAccepter.UpdatePose);
    }

    private void UpdatePose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B10;
        if (x0 == 0) goto B31;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B10;
        if (w8 == 0) goto B8;
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (w8 != 0) goto B9;
        goto B11;

    B8:
        UnresolvedCall();
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (w8 == 0) goto B11;

    B9:
        Streaming.ReceiveMotionAccepter.Cleanup(/* … */);

    B10:
        return;

    B11:
        goto B13;

    B12:
        // cmp w22, #0xa
        if (ArmCondition.EQ) goto B9;

    B13:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp x8, #0, #4, ne
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B18;

    B17:
        // cmp w25, w21
        if (ArmCondition.EQ) goto B12;

    B18:
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B31;
        if (x26 == 0) goto B31;
        if (ArmCondition.LT) goto B17;
        if (x8 == 0) goto B31;
        // cmp x11, x20
        if (ArmCondition.LE) goto B17;
        if (ArmCondition.MI) goto B12;
        if (ArmCondition.EQ) goto B29;

    B29:
        if (x9 == 0) goto B12;
        CallIndirect(x8);
        goto B12;

    B31:
        UnresolvedCall();
    }

    private void UpdatePose(long now, int id, CharacterCaptureData first, CharacterCaptureData second)
    {
        if (x4 == 0) goto B8;
        if (x3 == 0) goto B8;
        if (ArmCondition.MI) goto B7;
        if (ArmCondition.EQ) goto B5;

    B5:
        if (x10 == 0) goto B7;
        CallIndirect(x11);

    B7:
        return;

    B8:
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

    public bool get_IsPlayng()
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

    private void set_IsPlayng(bool value)
    {
        return;
    }

}
