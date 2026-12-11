// Sekai.Streaming.ReceiveStatusAccepter
namespace Sekai.Streaming;

class ReceiveStatusAccepter
{
    static ReceiveStatusAccepter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtil.SecToTicks(/* … */);
        return Result();
    }

    public ReceiveStatusAccepter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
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

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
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
        CallConstructor<System.Diagnostics.Stopwatch>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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

    protected virtual bool AcceptStatus(StatusData status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Streaming.StatusDataCache.GetCache(/* … */);
        if (x20 == 0) goto B8;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B7:
        // cmp x19, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    private void AdjustMcTimeline(ReceiveStatusAccepter.McTimelineAdjustInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B57;
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TimeUtil.TicksToSec(/* … */);
        if (x21 == 0) goto B57;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B17;
        goto B57;

    B16:
        CallIndirect(x8);
        if (x21 == 0) goto B57;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B30;

    B22:
        if (x20 == 0) goto B57;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B32;
        goto B57;

    B29:
        CallIndirect(x8);
        if (w0 != 0) goto B22;

    B30:
        return;

    B31:
        CallIndirect(x8);
        if (x20 == 0) goto B57;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B39;
        goto B57;

    B38:
        CallIndirect(x8);
        if (x20 == 0) goto B57;

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B46;
        goto B57;

    B45:
        CallIndirect(x8);
        if (x20 == 0) goto B57;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B57;

    B51:
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B59;

    B56:
        CallIndirect(x8);
        if (x19 != 0) goto B51;

    B57:
        UnresolvedCall();

    B58:

    B59:
        TailJumpIndirect(x3);
    }

    protected virtual void AdjustMcTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (w8 == 0) goto B20;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (x0 == 0) goto B19;
        goto B10;

    B8:
        if (w8 == 0) goto B18;
        Streaming.ReceiveStatusAccepter.McTimelineAdjustInfoCache.RestoreCache(/* … */);
        if (x0 == 0) goto B19;

    B10:
        // cmp w8, #0
        if (ArmCondition.LE) goto B20;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Peek(/* … */);
        if (x8 == 0) goto B19;
        if (x1 == 0) goto B19;
        // cmp x20, x8
        if (ArmCondition.LT) goto B20;
        Streaming.ReceiveStatusAccepter.AdjustMcTimeline(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x22 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B18:
        UnresolvedCall();
        Streaming.ReceiveStatusAccepter.McTimelineAdjustInfoCache.RestoreCache(/* … */);
        if (x0 != 0) goto B10;

    B19:
        UnresolvedCall();

    B20:
        return;
    }

    private void AdjustMusic(ReceiveStatusAccepter.MusicAdjustInfo info, bool judgeSmallDrift)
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
        if (x20 == 0) goto B62;
        if (x8 == 0) goto B70;
        if (x22 == 0) goto B95;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B71;
        goto B95;

    B70:
        if ((w21 & (1UL << 0)) != 0) goto B95;

    B10:
        return;

    B11:
        CallIndirect(x8);
        if (w0 == 0) goto B95;

    B71:
        if (x22 == 0) goto B62;
        if (x9 == 0) goto B72;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B72:
        UnresolvedCall();
        CallIndirect(x8);
        // fcmp d0, #0.0
        if (ArmCondition.HI) goto B20;
        goto B95;

    B19:
        CallIndirect(x8);
        // fcmp d0, #0.0
        if (ArmCondition.LS) goto B95;

    B20:
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        TimeUtil.TicksToSec(/* … */);
        if (x22 == 0) goto B62;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        // cmn w8, #1
        if (ArmCondition.EQ) goto B33;
        _ = UnityEngine.Time.frameCount;
        // cmp w0, w8
        if (ArmCondition.LE) goto B33;
        if (x8 != 0) goto B36;
        goto B10;

    B33:
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        // fcmp s9, s0
        if (ArmCondition.LE) goto B80;
        if (x8 == 0) goto B10;

    B36:
        if (x20 == 0) goto B62;
        if (x9 == 0) goto B79;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B85;
        if (ArmCondition.NE) goto B39;

    B79:
        UnresolvedCall();
        goto B86;

    B80:
        if (w21 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B95;
        // fcmp d0, #0.0
        if (ArmCondition.LS) goto B95;
        Streaming.ReceiveStatusAccepter.UpdateSmallDrift(/* … */);
        if (w0 == 0) goto B10;
        if (x8 != 0) goto B36;
        goto B10;

    B85:

    B86:
        CallIndirect(x8);
        if (x20 == 0) goto B62;
        if (x9 == 0) goto B87;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B46;

    B87:
        UnresolvedCall();
        goto B89;

    B88:

    B89:
        CallIndirect(x8);
        if (x20 == 0) goto B62;
        if (x9 == 0) goto B90;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B91;
        if (ArmCondition.NE) goto B53;

    B90:
        UnresolvedCall();
        goto B92;

    B91:

    B92:
        CallIndirect(x8);
        if (x20 == 0) goto B62;
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B93;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B94;

    B93:

    B94:
        CallIndirect(x8);
        _ = UnityEngine.Time.realtimeSinceStartup;

    B95:
        return;

    B62:
        UnresolvedCall();
    }

    protected virtual void AdjustMusic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B40;
        if (w8 == 0) goto B39;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (x0 == 0) goto B40;
        goto B26;

    B8:
        if (w8 == 0) goto B33;

    B24:
        Streaming.ReceiveStatusAccepter.MusicAdjustInfoCache.RestoreCache(/* … */);

    B25:
        if (x0 == 0) goto B40;

    B26:
        // cmp w8, #0
        if (ArmCondition.LE) goto B34;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Peek(/* … */);
        if (x27 == 0) goto B40;
        if (x8 == 0) goto B40;
        // cmp x22, x8
        if (ArmCondition.LT) goto B34;
        if (x0 == 0) goto B40;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x21 == 0) goto B25;
        Streaming.ReceiveStatusAccepter.AdjustMusic(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B33:
        UnresolvedCall();
        goto B24;

    B34:
        if (x21 == 0) goto B39;
        Streaming.ReceiveStatusAccepter.AdjustMusic(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        Streaming.ReceiveStatusAccepter.MusicAdjustInfoCache.RestoreCache(/* … */);

    B39:
        return;

    B40:
        UnresolvedCall();
    }

    private float CalcMusicStartTime(ReceiveStatusAccepter.SoundInfo info, long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtil.TicksToSec(/* … */);
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B8;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;
        goto B10;

    B8:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B12;

    B10:
        // tst x8, #1
        goto B13;

    B11:
        goto B13;

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private void CleanUp()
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
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B125;
        _ = System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (x0 == 0) goto B158;
        Streaming.StageStatusCache.RestoreCache(/* … */);
        goto B6;

    B125:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B126:
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B130;
        _ = System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (x0 == 0) goto B73;
        Streaming.CharacterStatusesCache.RestoreCache(/* … */);
        goto B17;

    B130:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B29:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B134;
        _ = System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (x0 == 0) goto B74;
        Streaming.CharacterStatusesCache.RestoreCache(/* … */);
        goto B29;

    B134:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B63;

    B120:

    B61:
        if (w8 == 0) goto B67;

    B62:
        Streaming.ReceiveStatusAccepter.SoundInfoCache.RestoreCache(/* … */);

    B63:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B68;
        _ = System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (x21 == 0) goto B75;
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        goto B120;

    B67:
        UnresolvedCall();
        goto B62;

    B68:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B69:
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B139;

    B137:

    B138:
        if (w8 == 0) goto B143;

    B51:
        Streaming.ReceiveStatusAccepter.MusicAdjustInfoCache.RestoreCache(/* … */);

    B139:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B144;
        _ = System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (x22 == 0) goto B76;
        if ((w8 & (1UL << 0)) != 0) goto B138;
        UnresolvedCall();
        goto B137;

    B143:
        UnresolvedCall();
        goto B51;

    B144:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B145:
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B150;

    B148:
        if (w8 == 0) goto B154;

    B149:
        Streaming.ReceiveStatusAccepter.SoundInfoCache.RestoreCache(/* … */);

    B150:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B155;
        _ = System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (x21 == 0) goto B77;
        if ((w8 & (1UL << 0)) != 0) goto B148;
        UnresolvedCall();
        goto B148;

    B154:
        UnresolvedCall();
        goto B149;

    B155:
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B156:
        if (x0 == 0) goto B159;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B159;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.RestoreCacheAll(/* … */);
        return;

    B158:
        UnresolvedCall();
        goto B78;

    B73:
        UnresolvedCall();
        goto B78;

    B74:
        UnresolvedCall();
        goto B78;

    B75:
        UnresolvedCall();
        goto B78;

    B76:
        UnresolvedCall();
        goto B78;

    B77:
        UnresolvedCall();

    B78:

    B159:
        UnresolvedCall();
        goto B91;
        goto B179;
        goto B99;
        goto B164;
        goto B169;
        goto B174;
        goto B91;
        goto B179;
        goto B99;
        goto B164;
        goto B169;
        goto B173;

    B164:
        // cmp w1, #1
        if (ArmCondition.NE) goto B168;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B35;
        goto B178;

    B168:
        UnresolvedCall();
        goto B115;

    B169:
        // cmp w1, #1
        if (ArmCondition.NE) goto B172;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();

    B172:
        UnresolvedCall();
        goto B115;

    B173:

    B174:
        // cmp w1, #1
        if (ArmCondition.NE) goto B177;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B126;
        UnresolvedCall();

    B177:
        UnresolvedCall();
        goto B115;

    B91:
        // cmp w1, #1
        if (ArmCondition.NE) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B156;

    B178:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        goto B115;

    B179:
        // cmp w1, #1
        if (ArmCondition.NE) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B145;
        goto B113;

    B98:
        UnresolvedCall();
        goto B115;

    B99:
        // cmp w1, #1
        if (ArmCondition.NE) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B69;

    B113:
        UnresolvedCall();

    B114:
        UnresolvedCall();

    B115:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void FixedUpdate()
    {
        CallIndirect(x9);
        TailJumpIndirect(x2);
    }

    public void OnChangedApplicationPause(bool pause)
    {
        TailCall(Sekai.Streaming.ReceiveStatusAccepter.SetSoundPlayState);
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Streaming.ReceiveStatusAccepter.CleanUp);
    }

    public void OnPause(bool pause)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (w21 == 0) goto B9;
        if (w9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B9:
        if (w9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B18;

    B14:
        TailJumpIndirect(x2);

    B15:

    B18:
        CallIndirect(x8);
        _ = UnityEngine.Time.frameCount;

    B17:
        return;
    }

    public void OnReset()
    {
        TailCall(Sekai.Streaming.ReceiveStatusAccepter.CleanUp);
    }

    private bool PlayMusic(ReceiveStatusAccepter.SoundInfo info, long ticks, bool preLoadFlag = true)
    {
        if (x8 == 0) goto B8;
        if (x1 == 0) goto B3;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B3:
        if (x8 == 0) goto B9;
        if (x23 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        UnresolvedCall();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private IEnumerator PlayMusicCoroutine(ReceiveStatusAccepter.SoundInfo info, long ticks, bool preLoadFlag = true)
    {
        // Generated implementations: 6, 716 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool PlaySE(ReceiveStatusAccepter.SoundInfo info, long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtil.TicksToSec(/* … */);
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool PlaySound(ReceiveStatusAccepter.SoundInfo info, long ticks, bool preLoadFlag = true)
    {
        if (x1 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B5;
        Streaming.ReceiveStatusAccepter.PlayMusic(/* … */);
        return Result();

    B4:
        Streaming.ReceiveStatusAccepter.PlaySE(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private void ResetSmallDrift()
    {
        return;
    }

    private void RetrieveCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;

    B6:
        _ = Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Count;
        // cmp w0, #0
        if (ArmCondition.LE) goto B18;
        if (x0 == 0) goto B12;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        Streaming.ReceiveStatusAccepter.RetrieveCache(/* … */);
        if (x20 == 0) goto B12;
        Streaming.StatusDataCache.RestoreCache(/* … */);
        if (x0 != 0) goto B6;

    B12:
        UnresolvedCall();

    B18:
        return;
    }

    private void RetrieveCache(StatusDataCache cache)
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

    B2:
        if (x20 == 0) goto B64;
        if (x20 == 0) goto B64;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Streaming.ReceiveStatusAccepter.MusicAdjustInfoCache.GetCache(/* … */);
        if (x21 == 0) goto B64;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Streaming.ReceiveStatusAccepter.McTimelineAdjustInfoCache.GetCache(/* … */);
        if (x21 == 0) goto B64;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        goto B13;

    B12:
        // cmp w21, w8
        if (ArmCondition.GE) goto B35;

    B13:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B64;
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        Streaming.ReceiveUtility.UpdateTimeStamp(/* … */);
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        Streaming.StageStatusCache.GetCache(/* … */);
        if (x23 == 0) goto B64;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Streaming.ReceiveStatusAccepter.SoundInfoCache.GetCache(/* … */);
        if (x23 == 0) goto B64;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Streaming.ReceiveStatusAccepter.SoundInfoCache.GetCache(/* … */);
        if (x23 == 0) goto B64;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B12;
        CallIndirect(x9);
        goto B12;

    B35:
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;

    B37:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B64;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;
        goto B42;

    B41:
        Streaming.ReceiveUtility.UpdateTimeStamp(/* … */);
        // cmp w28, w8
        if (ArmCondition.GE) goto B45;

    B42:
        if (x8 == 0) goto B64;
        if (w8 != 0) goto B41;
        UnresolvedCall();
        goto B41;

    B45:
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        Streaming.CharacterStatusesCache.GetCache(/* … */);
        if (x23 == 0) goto B64;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B37;

    B49:
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;

    B51:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B64;
        // cmp w8, #1
        if (ArmCondition.LT) goto B59;
        goto B56;

    B70:
        Streaming.ReceiveUtility.UpdateTimeStamp(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B59;

    B56:
        if (x8 == 0) goto B64;
        if (w9 != 0) goto B70;
        UnresolvedCall();
        goto B70;

    B59:
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        Streaming.CharacterStatusesCache.GetCache(/* … */);
        if (x23 == 0) goto B64;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B51;

    B63:
        return;

    B64:
        UnresolvedCall();
    }

    private void SetChangeStageStatusAfterCacheClear(bool isChangeAfterCacheClear)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void SetMute(bool isMute)
    {
        TailCall(Sekai.Streaming.ReceiveStatusAccepter.SetSoundPlayState);
    }

    private void SetSoundPlayState(bool isPlay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (x20 == 0) goto B22;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B22;
        Streaming.ReceiveStatusAccepter.PlayMusic(/* … */);
        goto B22;

    B39:
        if (x8 == 0) goto B40;
        CallIndirect(x9);

    B40:
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TimeUtil.TicksToSec(/* … */);
        if (x8 == 0) goto B35;
        CallIndirect(x9);

    B22:
        if (x20 == 0) goto B4;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B28;
        if (w8 != 0) goto B4;
        Streaming.ReceiveStatusAccepter.PlayMusic(/* … */);

    B4:
        return;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x8 == 0) goto B4;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        TimeUtil.TicksToSec(/* … */);
        if (x8 == 0) goto B35;
        CallIndirect(x9);
        return;

    B35:
        UnresolvedCall();
    }

    public void Setup()
    {
        TailCall(Sekai.Streaming.ReceiveStatusAccepter.SetupSubscribeAccepter);
    }

    public bool SetupSubscribeAccepter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Object.name;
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
        return Result();

    B4:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Streaming.ReceiveStatusAccepter.RetrieveCache(/* … */);
        Streaming.ReceiveStatusAccepter.UpdateStageStatus(/* … */);
        Streaming.ReceiveStatusAccepter.UpdateCharacterStatus(/* … */);
        Streaming.ReceiveStatusAccepter.UpdateReservedCharacterStatus(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Streaming.ReceiveStatusAccepter.UpdateSound(/* … */);
        TailCall(Sekai.Streaming.ReceiveStatusAccepter.UpdateSound);
    }

    private void UpdateCharacterStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B33;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (x0 == 0) goto B23;

    B10:
        // cmp w8, #0
        if (ArmCondition.LE) goto B33;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Peek(/* … */);
        if (x8 == 0) goto B23;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        if (x1 == 0) goto B23;
        if (w8 == 0) goto B25;
        if (x8 == 0) goto B23;
        // cmp x20, x8
        if (ArmCondition.LT) goto B33;
        Streaming.ReceiveStatusAccepter.UpdateCharacterStatus(/* … */);

    B18:
        if (x0 == 0) goto B23;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x0 == 0) goto B23;
        Streaming.CharacterStatusesCache.RestoreCache(/* … */);
        if (x0 != 0) goto B10;

    B23:
        UnresolvedCall();

    B33:
        return;

    B25:
        UnresolvedCall();
    }

    private void UpdateCharacterStatus(CharacterStatus[] data, int validCount, long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B101;
        if (x8 == 0) goto B16;
        // cmp w8, w21
        if (ArmCondition.NE) goto B16;
        // cmp w21, #1
        if (ArmCondition.LT) goto B101;
        if (x19 == 0) goto B106;

    B9:
        if (x8 == 0) goto B50;
        // cmp w23, w9
        if (ArmCondition.HS) goto B52;
        // cmp w23, w9
        if (ArmCondition.HS) goto B52;
        if (x0 == 0) goto B50;
        Streaming.CharacterStatus.IsEqualsExcluseTime(/* … */);
        if (w0 == 0) goto B16;
        // cmp w25, w23
        if (ArmCondition.NE) goto B9;
        goto B101;

    B16:
        if (w8 == 0) goto B19;
        System.Math.Min(/* … */);
        // cmp w0, #1
        if (ArmCondition.GE) goto B70;
        goto B78;

    B19:
        UnresolvedCall();
        System.Math.Min(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B78;

    B70:
        if (x19 == 0) goto B50;
        if (x9 == 0) goto B102;

    B72:
        // cmp w10, w12
        if (ArmCondition.EQ) goto B52;
        if (x14 == 0) goto B50;
        // cmp w12, w15
        if (ArmCondition.HS) goto B52;
        if (x15 == 0) goto B50;
        // cmp w12, w16
        if (ArmCondition.HS) goto B52;
        if (x15 == 0) goto B50;
        // cmp w12, w16
        if (ArmCondition.HS) goto B52;
        // cmp w11, w12
        if (ArmCondition.NE) goto B72;
        // cmp w11, #9
        if (ArmCondition.GT) goto B30;

    B78:
        if (x10 == 0) goto B50;

    B80:
        // cmp w0, w8
        if (ArmCondition.HS) goto B52;
        if (x11 == 0) goto B50;
        // cmp w0, w12
        if (ArmCondition.HS) goto B52;
        if (x11 == 0) goto B50;
        // cmp w0, w12
        if (ArmCondition.HS) goto B52;
        // cmp x9, #0x2a
        if (ArmCondition.NE) goto B80;

    B30:
        if (x8 == 0) goto B86;
        CallIndirect(x9);

    B86:
        if (x8 == 0) goto B88;
        // cmp w8, w21
        if (ArmCondition.EQ) goto B94;

    B88:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, #1
        if (ArmCondition.LT) goto B101;

    B90:
        UnresolvedCall();
        CallConstructor<Streaming.CharacterStatus>(/* … */);
        if (x27 == 0) goto B50;
        if (x22 == 0) goto B92;
        UnresolvedCall();
        if (x0 == 0) goto B48;

    B92:
        // cmp x23, x8
        if (ArmCondition.HS) goto B52;
        UnresolvedCall();
        // cmp x26, x23
        if (ArmCondition.NE) goto B90;

    B94:
        // cmp w21, #1
        if (ArmCondition.LT) goto B101;
        if (x19 == 0) goto B104;

    B43:
        if (x8 == 0) goto B50;
        // cmp w22, w9
        if (ArmCondition.HS) goto B52;
        // cmp w22, w9
        if (ArmCondition.HS) goto B52;
        if (x0 == 0) goto B50;
        Streaming.CharacterStatus.Copy(/* … */);
        // cmp w21, w22
        if (ArmCondition.NE) goto B43;

    B101:
        return;

    B48:
        UnresolvedCall();
        UnresolvedCall();

    B102:
        if (w10 == 0) goto B52;
        UnresolvedCall();

    B104:
        if (x8 == 0) goto B50;
        if (w8 == 0) goto B52;

    B50:
        UnresolvedCall();

    B106:
        if (x8 != 0) goto B50;

    B52:
        UnresolvedCall();
    }

    private void UpdateReservedCharacterStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B33;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (x0 == 0) goto B23;

    B10:
        // cmp w8, #0
        if (ArmCondition.LE) goto B33;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Peek(/* … */);
        if (x8 == 0) goto B23;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        if (x1 == 0) goto B23;
        if (w8 == 0) goto B25;
        if (x8 == 0) goto B23;
        // cmp x20, x8
        if (ArmCondition.LT) goto B33;
        Streaming.ReceiveStatusAccepter.UpdateReservedCharacterStatus(/* … */);

    B18:
        if (x0 == 0) goto B23;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x0 == 0) goto B23;
        Streaming.CharacterStatusesCache.RestoreCache(/* … */);
        if (x0 != 0) goto B10;

    B23:
        UnresolvedCall();

    B33:
        return;

    B25:
        UnresolvedCall();
    }

    private void UpdateReservedCharacterStatus(CharacterStatus[] data, int validCount, long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        System.Math.Min(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B35;
        if (x20 == 0) goto B19;
        if (x10 == 0) goto B42;

    B31:
        // cmp w11, w12
        if (ArmCondition.EQ) goto B17;
        if (x14 == 0) goto B19;
        // cmp w12, w15
        if (ArmCondition.HS) goto B17;
        // cmp w9, w12
        if (ArmCondition.NE) goto B31;
        // cmp w9, #9
        if (ArmCondition.GT) goto B13;

    B35:
        if (x10 == 0) goto B19;
        // cmp x12, x13
        // cmp x12, #0x14
        // ccmp w9, w12, #0, hs
        if (ArmCondition.LO) goto B21;

    B38:
        if (ArmCondition.NE) goto B38;

    B21:

    B39:
        // cmp w9, w8
        if (ArmCondition.HS) goto B17;
        // cmp w11, #0xa
        if (ArmCondition.NE) goto B39;

    B13:
        if (x8 == 0) goto B41;
        CallIndirect(x9);

    B41:
        return;

    B42:
        if (w11 != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:

    B19:
        UnresolvedCall();
    }

    private bool UpdateSmallDrift(double diff)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B6;

    B5:
        return Result();

    B6:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s1, s0
        if (ArmCondition.MI) goto B5;
        // fcmp d8, #0.0
        // cmp w9, w10
        if (ArmCondition.EQ) goto B11;
        _ = UnityEngine.Time.realtimeSinceStartup;

    B11:
        _ = UnityEngine.Time.frameCount;
        // cmp w21, w0
        if (ArmCondition.NE) goto B14;
        // cmp w8, #3
        if (ArmCondition.GE) goto B15;

    B13:
        return Result();

    B14:
        _ = UnityEngine.Time.frameCount;
        // cmp w8, #3
        if (ArmCondition.LT) goto B13;

    B15:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s1, s0
        return Result();
    }

    private void UpdateSound(Queue<ReceiveStatusAccepter.SoundInfoCache> queue, long playTime, ref ReceiveStatusAccepter.SoundInfo latestInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B30;
        if (w8 == 0) goto B29;
        if (w8 == 0) goto B32;
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        // cmp w8, #1
        if (ArmCondition.GE) goto B8;
        goto B29;

    B32:
        UnresolvedCall();
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;

    B8:
        goto B11;

    B9:
        if (w8 == 0) goto B23;
        Streaming.ReceiveStatusAccepter.SoundInfoCache.RestoreCache(/* … */);
        // cmp w8, #0
        if (ArmCondition.LE) goto B29;

    B11:
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Peek(/* … */);
        if (x8 == 0) goto B30;
        if (x26 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        // cmp x27, #0
        if (ArmCondition.LE) goto B26;
        goto B29;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        // cmp x27, x8
        if (ArmCondition.LE) goto B26;
        goto B29;

    B23:
        UnresolvedCall();
        Streaming.ReceiveStatusAccepter.SoundInfoCache.RestoreCache(/* … */);
        // cmp w8, #0
        if (ArmCondition.GT) goto B11;
        goto B29;

    B25:
        // cmp x27, #1
        if (ArmCondition.GE) goto B29;

    B26:
        Streaming.ReceiveStatusAccepter.UpdateSound(/* … */);
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x26 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private void UpdateSound(ReceiveStatusAccepter.SoundInfo info, long ticks, ref ReceiveStatusAccepter.SoundInfo latestInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x19 == 0) goto B19;
        Streaming.ReceiveStatusAccepter.SoundInfo.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B3;
        Streaming.ReceiveStatusAccepter.PlayMusic(/* … */);
        goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B16;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TimeUtil.TicksToSec(/* … */);
        if (x8 == 0) goto B19;
        CallIndirect(x9);

    B16:
        if (x8 == 0) goto B18;

    B3:
        return;

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return;

    B19:
        UnresolvedCall();
    }

    private void UpdateStageStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (w8 == 0) goto B26;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if (x0 == 0) goto B19;

    B10:
        // cmp w8, #0
        if (ArmCondition.LE) goto B26;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Peek(/* … */);
        if (x8 == 0) goto B19;
        if (x1 == 0) goto B19;
        // cmp x20, x8
        if (ArmCondition.LT) goto B26;
        Streaming.ReceiveStatusAccepter.UpdateStageStatus(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x0 == 0) goto B19;
        Streaming.StageStatusCache.RestoreCache(/* … */);
        if (x0 != 0) goto B10;

    B19:
        UnresolvedCall();

    B26:
        return;
    }

    private void UpdateStageStatus(StageStatus data, long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B188;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B188:
        if ((w8 & (1UL << 0)) != 0) goto B186;
        if (x22 == 0) goto B7;
        if (x19 == 0) goto B187;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        goto B13;

    B7:
        if (x8 == 0) goto B10;
        if (x19 == 0) goto B187;
        CallIndirect(x9);

    B10:
        if (x22 == 0) goto B32;
        if (x19 == 0) goto B187;

    B13:
        if (x8 == 0) goto B187;
        if ((w9 & (1UL << 0)) != 0) goto B189;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B189:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B190;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B190:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B191;
        UnresolvedCall();

    B191:
        UnresolvedCall();
        // cmp w24, w22
        if (ArmCondition.NE) goto B33;
        // cmp w26, w8
        if (ArmCondition.NE) goto B33;
        if (x8 != 0) goto B39;
        goto B187;

    B32:

    B33:
        if (x8 == 0) goto B36;
        if (x19 == 0) goto B187;
        CallIndirect(x9);

    B36:
        if (w25 == 0) goto B44;
        if (x19 == 0) goto B187;
        if (x8 == 0) goto B187;

    B39:
        // fcmp s0, s1
        if (ArmCondition.NE) goto B56;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B61;

    B41:
        // fcmp s0, s1
        if (ArmCondition.NE) goto B66;

    B42:
        // cmp w9, w10
        if (ArmCondition.NE) goto B74;
        goto B71;

    B44:
        if (x8 == 0) goto B57;

    B45:
        if (x19 == 0) goto B187;
        CallIndirect(x9);
        if (w22 != 0) goto B58;

    B47:
        if (x8 == 0) goto B62;

    B48:
        if (x19 == 0) goto B187;
        CallIndirect(x9);
        if (w22 != 0) goto B63;

    B50:
        if (x8 == 0) goto B67;

    B51:
        if (x19 == 0) goto B187;
        CallIndirect(x9);
        if (w22 != 0) goto B68;

    B53:
        if (x19 == 0) goto B187;
        if (x8 != 0) goto B75;
        goto B76;

    B56:
        if (x8 != 0) goto B45;

    B57:
        if (w22 == 0) goto B47;

    B58:
        if (x19 == 0) goto B187;
        if (x8 == 0) goto B187;
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B41;

    B61:
        if (x8 != 0) goto B48;

    B62:
        if (w22 == 0) goto B50;

    B63:
        if (x19 == 0) goto B187;
        if (x8 == 0) goto B187;
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B42;

    B66:
        if (x8 != 0) goto B51;

    B67:
        if (w22 == 0) goto B53;

    B68:
        if (x19 == 0) goto B187;
        if (x8 == 0) goto B187;
        // cmp w9, w10
        if (ArmCondition.NE) goto B74;

    B71:
        // cmp w9, w10
        if (ArmCondition.NE) goto B74;
        // cmp w9, w10
        if (ArmCondition.NE) goto B74;
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B79;

    B74:
        if (x8 == 0) goto B76;

    B75:
        CallIndirect(x9);

    B76:
        if (w22 == 0) goto B83;
        if (x8 == 0) goto B187;

    B79:
        // cmp w9, w10
        if (ArmCondition.NE) goto B82;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B82;
        goto B88;

    B82:

    B83:
        if (x8 == 0) goto B85;
        CallIndirect(x9);

    B85:
        if (w22 == 0) goto B91;
        if (x8 == 0) goto B187;

    B88:
        if ((w9 & (1UL << 0)) != 0) goto B193;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B93;
        goto B94;

    B91:
        goto B105;

    B193:
        if ((w9 & (1UL << 0)) != 0) goto B94;

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B194;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B98;
        goto B99;

    B194:
        if ((w9 & (1UL << 0)) != 0) goto B99;

    B98:
        UnresolvedCall();

    B99:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();

    B101:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B195;
        UnresolvedCall();

    B195:
        UnresolvedCall();
        // cmp w24, w22
        if (ArmCondition.NE) goto B105;
        // cmp w26, w8
        if (ArmCondition.EQ) goto B109;

    B105:
        if (x8 == 0) goto B107;
        CallIndirect(x9);

    B107:
        if (w25 == 0) goto B113;

    B109:
        if (x8 == 0) goto B187;
        // cmp w9, w10
        if (ArmCondition.EQ) goto B118;
        if (x23 != 0) goto B114;
        goto B115;

    B113:
        if (x23 == 0) goto B115;

    B114:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x8);

    B115:
        if (w22 == 0) goto B120;
        if (x8 == 0) goto B187;

    B118:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B125;

    B120:
        if (x8 == 0) goto B122;
        CallIndirect(x9);

    B122:
        if (w22 == 0) goto B127;
        if (x8 == 0) goto B187;

    B125:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B132;

    B127:
        if (x8 == 0) goto B129;
        CallIndirect(x9);

    B129:
        if (w22 == 0) goto B134;
        if (x8 == 0) goto B187;

    B132:
        // cmp w9, w10
        if (ArmCondition.EQ) goto B139;

    B134:
        if (x8 == 0) goto B136;
        CallIndirect(x9);

    B136:
        if (w22 == 0) goto B141;
        if (x8 == 0) goto B187;

    B139:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B146;

    B141:
        if (x8 == 0) goto B143;
        CallIndirect(x9);

    B143:
        if (w22 == 0) goto B148;
        if (x8 == 0) goto B187;

    B146:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B197;

    B148:
        if (x8 == 0) goto B150;
        CallIndirect(x9);

    B150:
        if (w22 == 0) goto B161;
        if (x8 == 0) goto B187;

    B197:
        if ((w8 & (1UL << 0)) != 0) goto B155;
        UnresolvedCall();

    B155:
        // fcmp s0, s1
        // fcmp s2, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B160;
        if (x9 == 0) goto B187;
        if ((w8 & (1UL << 0)) != 0) goto B201;
        UnresolvedCall();

    B201:
        // fcmp s1, s2
        // fcmp s1, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B160;
        if (x8 == 0) goto B187;
        // fcmp s3, s4
        // fcmp s3, s0
        // fcmp s1, s3
        if (ArmCondition.PL) goto B160;
        // fcmp s3, s4
        // fcmp s3, s0
        // fcmp s1, s0
        if (ArmCondition.MI) goto B165;

    B160:

    B161:
        if (x8 == 0) goto B163;
        CallIndirect(x9);

    B163:
        if (w22 == 0) goto B173;

    B165:
        if (x8 == 0) goto B187;
        // cmp w9, w10
        if (ArmCondition.NE) goto B172;
        if ((w8 & (1UL << 0)) != 0) goto B203;
        UnresolvedCall();

    B203:
        // fcmp s0, s1
        // fcmp s2, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B172;
        if (x9 == 0) goto B187;
        if ((w8 & (1UL << 0)) != 0) goto B207;
        UnresolvedCall();

    B207:
        // fcmp s1, s2
        // fcmp s1, s0
        // fcmp s1, s0
        if (ArmCondition.MI) goto B177;

    B172:

    B173:
        if (x9 == 0) goto B175;
        CallIndirect(x8);

    B175:
        if (w22 == 0) goto B181;

    B177:
        if (x8 == 0) goto B187;
        // cmp w9, w8
        if (ArmCondition.NE) goto B181;
        if (w23 != 0) goto B208;
        goto B186;

    B181:
        if (x8 == 0) goto B208;
        CallIndirect(x9);

    B208:
        if (x0 != 0) goto B210;
        UnresolvedCall();
        CallConstructor<Streaming.StageStatus>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B187;

    B210:
        Streaming.StageStatus.Copy(/* … */);

    B186:
        return;

    B187:
        UnresolvedCall();
    }

    public string get_AccepterName()
    {
        return Result();
    }

    public bool get_EnableSmallDriftAdjust()
    {
        return Result();
    }

    public bool get_IsMuteCharacterStatus()
    {
        return Result();
    }

    public bool get_IsMuteStageStatus()
    {
        return Result();
    }

    private void set_AccepterName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_EnableSmallDriftAdjust(bool value)
    {
        return;
    }

    public void set_IsMuteCharacterStatus(bool value)
    {
        return;
    }

    public void set_IsMuteStageStatus(bool value)
    {
        return;
    }

}
