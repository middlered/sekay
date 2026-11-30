// Sekai.Streaming.RealTimeLiveStandardTimer
namespace Sekai.Streaming;

class RealTimeLiveStandardTimer
{
    public RealTimeLiveStandardTimer()
    {
        TailCall(System.Object..ctor);
    }

    public float get_ElapsedSeconds()
    {
        TailCall(UnityEngine.Time.get_time);
    }

    public bool get_IsPause()
    {
        return Result();
    }

    public long get_Ticks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        return Result();
    }

}
