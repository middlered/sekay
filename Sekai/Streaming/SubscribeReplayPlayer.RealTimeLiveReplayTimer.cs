// Sekai.Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer
namespace Sekai.Streaming;

class SubscribeReplayPlayer.RealTimeLiveReplayTimer
{
    public RealTimeLiveReplayTimer(long baseTime)
    {
        CallConstructor<System.Object>(/* … */);
        Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.UpdateOffsetTicks(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B6:
        Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.UpdateOffsetTicks(/* … */);
        return Result();
    }

    private void UpdateOffsetTicks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;

    B11:
        return;
    }

    public long get_BaseTicks()
    {
        return Result();
    }

    public float get_ElapsedSeconds()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        goto B14;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();

    B5:
        TimeUtil.TicksToSec(/* … */);
        return Result();
    }

    public long get_ElapsedTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        return Result();
    }

    public bool get_IsPause()
    {
        return Result();
    }

    public long get_OffsetTicks()
    {
        return Result();
    }

    public long get_StartTicks()
    {
        return Result();
    }

    public long get_Ticks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        return Result();
    }

    private void set_BaseTicks(long value)
    {
        TailCall(Sekai.Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.UpdateOffsetTicks);
    }

    public void set_ElapsedTime(long value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B6:
        Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.UpdateOffsetTicks(/* … */);
        return;
    }

    public void set_IsPause(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();

    B1:
        if (w20 == 0) goto B6;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        goto B13;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B12:
        Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.UpdateOffsetTicks(/* … */);

    B13:
        Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.UpdateOffsetTicks(/* … */);
        return;
    }

    private void set_OffsetTicks(long value)
    {
        return;
    }

}
