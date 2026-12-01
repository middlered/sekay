// Sekai.Streaming.ReceiveUtility
namespace Sekai.Streaming;

class ReceiveUtility
{
    static ReceiveUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public static void AddSize(uint size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Threading.Monitor.Enter(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B7:
        System.Threading.Monitor.Exit(/* … */);

    B8:
        if (x20 != 0) goto B10;
        return;

    B10:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        goto B8;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Threading.Monitor.Enter(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = UnityEngine.Time.realtimeSinceStartup;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B7:
        System.Threading.Monitor.Exit(/* … */);

    B8:
        if (x19 != 0) goto B10;
        return;

    B10:
        UnresolvedCall();
        goto B11;

    B11:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        goto B8;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void UpdateAverage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Threading.Monitor.Enter(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (w8 == 0) goto B8;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B9;

    B23:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        goto B13;

    B8:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LT) goto B23;

    B9:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = UnityEngine.Time.realtimeSinceStartup;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;

    B12:
        System.Threading.Monitor.Exit(/* … */);

    B13:
        if (x19 != 0) goto B15;
        return;

    B15:
        UnresolvedCall();
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        goto B13;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void UpdateTimeStamp(long timestamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Threading.Monitor.Enter(/* … */);
        if (w8 == 0) goto B10;
        // cmp x9, x19
        if (ArmCondition.GE) goto B22;

    B6:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        goto B13;

    B10:
        UnresolvedCall();
        // cmp x9, x19
        if (ArmCondition.LT) goto B6;

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;

    B12:
        System.Threading.Monitor.Exit(/* … */);

    B13:
        if (x20 != 0) goto B15;
        return;

    B15:
        UnresolvedCall();
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static float get_BufferTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Threading.Monitor.Enter(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        Streaming.RealTimeLiveTimeManager.TicksToSecond(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;

    B9:
        System.Threading.Monitor.Exit(/* … */);

    B10:
        if (x19 != 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();
        goto B15;
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        goto B10;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static float get_ReceiveKBytePerSec()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Streaming.ReceiveUtility.UpdateAverage(/* … */);
        System.Threading.Monitor.Enter(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B7:
        System.Threading.Monitor.Exit(/* … */);

    B8:
        if (x19 != 0) goto B10;
        return Result();

    B10:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        goto B8;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ulong get_TotalReceiveSize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Threading.Monitor.Enter(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B7:
        System.Threading.Monitor.Exit(/* … */);

    B8:
        if (x19 != 0) goto B10;
        return Result();

    B10:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        goto B8;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
