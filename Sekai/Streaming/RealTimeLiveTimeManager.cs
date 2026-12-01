// Sekai.Streaming.RealTimeLiveTimeManager
namespace Sekai.Streaming;

class RealTimeLiveTimeManager
{
    static RealTimeLiveTimeManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public static long SecondToTicks(double seconds)
    {
        // fcmp d0, d1
        return Result();
    }

    public static double TicksToSecond(long ticks)
    {
        return Result();
    }

    public static float get_ElapsedSeconds()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B17;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B3:
        if (w8 == 0) goto B13;

    B4:
        if (x19 == 0) goto B14;

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B14:
        UnresolvedCall();

    B15:
        TailJumpIndirect(x2);
    }

    public static long get_ElapsedTicks()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B18;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B3:
        if (w8 == 0) goto B13;

    B4:
        if (x19 == 0) goto B14;

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B16;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B14:
        UnresolvedCall();

    B15:

    B16:
        CallIndirect(x8);
        // fcmp d0, d1
        return Result();
    }

    public static bool get_IsPause()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B17;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B3:
        if (w8 == 0) goto B13;

    B4:
        if (x19 == 0) goto B14;

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B14:
        UnresolvedCall();

    B15:
        TailJumpIndirect(x2);
    }

    public static double get_Seconds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        return Result();
    }

    public static long get_Ticks()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B17;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B3:
        if (w8 == 0) goto B13;

    B4:
        if (x19 == 0) goto B14;

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B14:
        UnresolvedCall();

    B15:
        TailJumpIndirect(x2);
    }

    public static IRealTimeLiveTimer get_Timer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static void set_Timer(IRealTimeLiveTimer value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Unresolved);
    }

}
